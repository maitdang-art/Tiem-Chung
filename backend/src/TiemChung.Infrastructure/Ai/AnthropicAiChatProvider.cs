using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Infrastructure.Ai;

/// <summary>
/// Gọi Claude qua Anthropic Messages API (SDK chính thức). Lỗi API không làm hỏng cuộc trò chuyện:
/// ghi log rồi trả lời từ tài liệu như chế độ ngoại tuyến.
/// </summary>
public class AnthropicAiChatProvider(AnthropicClient client, IOptions<AiOptions> options, ILogger<AnthropicAiChatProvider> logger)
    : IAiChatProvider
{
    /// <summary>Khi mô hình từ chối vì chính sách an toàn, máy chủ tự thử lại bằng mô hình dự phòng mặc định.</summary>
    private const string BetaFallback = "server-side-fallback-2026-07-01";

    public async Task<string> TraLoiAsync(AiYeuCau yeuCau, CancellationToken ct = default)
    {
        var cauHinh = options.Value;
        // Không gửi nhiệt độ: Messages API (phiên bản 2026-10-21) đã bỏ temperature – gửi lên sẽ bị lỗi 400.
        // Giá trị NhietDo vẫn lưu trong CauHinhAi để tham khảo/cho nhà cung cấp khác.
        var thamSo = new MessageCreateParams
        {
            Model = yeuCau.MoHinh,
            MaxTokens = cauHinh.MaxTokens,
            System = yeuCau.PromptHeThong,
            Messages = yeuCau.TinNhan.Select(t => t.VaiTro == AiTinNhan.TroLy
                ? (BetaMessageParam)new BetaAssistantMessageParam { Content = t.NoiDung }
                : new BetaUserMessageParam { Content = t.NoiDung }).ToList(),
            Betas = [BetaFallback],
            Fallbacks = new Default(),
            OutputConfig = string.IsNullOrWhiteSpace(cauHinh.Effort) ? null : new BetaOutputConfig { Effort = cauHinh.Effort },
        };

        try
        {
            var phanHoi = await client.Beta.Messages.Create(thamSo, ct);
            if (phanHoi.StopReason?.Raw() == "refusal") return NoiDungAi.TuChoi;

            var vanBan = string.Join("\n\n", phanHoi.Content.Select(b => b.Value).OfType<BetaTextBlock>().Select(b => b.Text)).Trim();
            if (phanHoi.StopReason?.Raw() == "max_tokens")
                logger.LogWarning("Câu trả lời AI bị cắt do chạm giới hạn {MaxTokens} token", cauHinh.MaxTokens);
            return vanBan;
        }
        catch (AnthropicRateLimitException ex)
        {
            logger.LogWarning(ex, "Anthropic API quá tải (429) sau khi đã thử lại");
        }
        catch (Anthropic5xxException ex)
        {
            logger.LogWarning(ex, "Anthropic API lỗi máy chủ");
        }
        catch (AnthropicIOException ex)
        {
            logger.LogWarning(ex, "Không kết nối được Anthropic API");
        }
        catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Anthropic API phản hồi quá thời gian chờ");
        }
        catch (AnthropicApiException ex)
        {
            // 400/401/403/404: thường do khóa API sai hoặc mã mô hình trong cấu hình AI không tồn tại
            logger.LogError(ex, "Anthropic API từ chối yêu cầu – kiểm tra Ai:ApiKey và mã mô hình {MoHinh}", yeuCau.MoHinh);
        }
        return NoiDungAi.SoanTraLoiTuNguCanh(yeuCau.NguCanh, NoiDungAi.GhiChuAiGianDoan);
    }
}
