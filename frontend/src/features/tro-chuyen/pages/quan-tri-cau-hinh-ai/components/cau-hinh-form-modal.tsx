import { AutoComplete, Form, Input, InputNumber, Modal } from 'antd'
import { useEffect } from 'react'
import { MO_HINH_AI_GOI_Y } from '@/features/tro-chuyen/constants'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import cauHinhAiService from '@/features/tro-chuyen/api/cau-hinh-ai-service'
import type { CauHinhAi, LuuCauHinhAiRequest } from '@/features/tro-chuyen/types/chat-ai'
import { applyFormErrors } from '@/utils/error'

interface Props {
  open: boolean
  /** null = thêm mới */
  cauHinh: CauHinhAi | null
  onClose: () => void
  invalidateKey: readonly unknown[]
}

export function CauHinhFormModal({ open, cauHinh, onClose, invalidateKey }: Props) {
  const [form] = Form.useForm<LuuCauHinhAiRequest>()
  const invalidateQueries = [invalidateKey]
  const tao = useBaseMutation({ mutationFn: cauHinhAiService.create, invalidateQueries })
  const sua = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: LuuCauHinhAiRequest }) => cauHinhAiService.update(id, data),
    invalidateQueries,
  })

  useEffect(() => {
    if (!open) return
    form.resetFields()
    if (cauHinh) form.setFieldsValue(cauHinh)
  }, [open, cauHinh, form])

  const onFinish = (data: LuuCauHinhAiRequest) => {
    const callbacks = { onSuccess: onClose, onError: (e: unknown) => applyFormErrors(form, e) }
    if (cauHinh) sua.mutate({ id: cauHinh.maCauHinh, data }, callbacks)
    else tao.mutate(data, callbacks)
  }

  return (
    <Modal
      open={open}
      title={cauHinh ? 'Sửa cấu hình AI' : 'Thêm cấu hình AI'}
      okText="Lưu"
      width={720}
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={tao.isPending || sua.isPending}
      destroyOnHidden
    >
      <Form
        form={form}
        layout="vertical"
        onFinish={onFinish}
        initialValues={{ moHinhAi: 'claude-opus-5-5', nhietDo: 0.3 }}
      >
        <Form.Item
          name="tenCauHinh"
          label="Tên cấu hình"
          rules={[{ required: true, message: 'Nhập tên cấu hình' }, { max: 100 }]}
        >
          <Input />
        </Form.Item>
        <Form.Item
          name="moHinhAi"
          label="Mã mô hình AI"
          rules={[{ required: true, message: 'Nhập mã mô hình' }]}
          tooltip="Mã mô hình Claude dùng khi gọi Anthropic API. Có thể chọn gợi ý hoặc nhập mã khác."
        >
          <AutoComplete options={MO_HINH_AI_GOI_Y} />
        </Form.Item>
        <Form.Item
          name="promptHeThong"
          label="Prompt hệ thống"
          rules={[{ required: true, message: 'Nhập prompt hệ thống' }, { max: 8000 }]}
          extra="Hệ thống tự thêm quy tắc bắt buộc (chỉ dùng tài liệu/Rule Engine, không bịa lịch tiêm, lời nhắc tham khảo) và ngữ cảnh tìm được."
        >
          <Input.TextArea autoSize={{ minRows: 5, maxRows: 14 }} />
        </Form.Item>
        <Form.Item
          name="nhietDo"
          label="Nhiệt độ (0–1)"
          rules={[{ required: true, message: 'Nhập nhiệt độ' }]}
          extra="Lưu theo cấu hình. Các mô hình Claude hiện tại luôn dùng nhiệt độ mặc định của API nên giá trị này không được gửi lên."
        >
          <InputNumber min={0} max={1} step={0.1} style={{ width: 160 }} />
        </Form.Item>
      </Form>
    </Modal>
  )
}
