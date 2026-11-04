namespace TiemChung.Application.Dtos.NhacLich.Responses;

/// <summary>Số thông báo đã tạo trong một lần chạy tác vụ nhắc lịch.</summary>
public record KetQuaNhacLichResponse(int NhacLichHen, int NhacMuiTiep)
{
    public int Tong => NhacLichHen + NhacMuiTiep;
}
