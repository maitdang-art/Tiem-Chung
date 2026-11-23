import { UploadOutlined } from '@ant-design/icons'
import { Button, Form, Input, Modal, Select, Upload, type UploadFile } from 'antd'
import { useEffect } from 'react'
import { LOAI_TAI_LIEU, toOptions } from '@/constants/status'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import taiLieuAiService from '@/features/tro-chuyen/api/tai-lieu-ai-service'
import { applyFormErrors } from '@/utils/error'

interface FormValues {
  tenTaiLieu: string
  loaiTaiLieu: string
  file: UploadFile[]
}

interface Props {
  open: boolean
  onClose: () => void
  invalidateKey: readonly unknown[]
}

const KICH_THUOC_TOI_DA = 2 * 1024 * 1024

/** Tải lên tài liệu .txt/.md cho kho tri thức AI. */
export function TaiLenModal({ open, onClose, invalidateKey }: Props) {
  const [form] = Form.useForm<FormValues>()
  const tao = useBaseMutation({ mutationFn: taiLieuAiService.create, invalidateQueries: [invalidateKey] })

  useEffect(() => {
    if (open) form.resetFields()
  }, [open, form])

  const onFinish = (v: FormValues) => {
    const file = v.file[0]?.originFileObj
    if (!file) return
    tao.mutate(
      { tenTaiLieu: v.tenTaiLieu, loaiTaiLieu: v.loaiTaiLieu, file },
      { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) },
    )
  }

  return (
    <Modal
      open={open}
      title="Thêm tài liệu tri thức"
      okText="Tải lên"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={tao.isPending}
      destroyOnHidden
    >
      <Form form={form} layout="vertical" onFinish={onFinish} initialValues={{ loaiTaiLieu: 'HUONG_DAN_Y_KHOA' }}>
        <Form.Item
          name="tenTaiLieu"
          label="Tên tài liệu"
          rules={[{ required: true, message: 'Nhập tên tài liệu' }, { max: 200 }]}
          tooltip="Tên này được AI dùng khi trích nguồn"
        >
          <Input />
        </Form.Item>
        <Form.Item name="loaiTaiLieu" label="Loại tài liệu" rules={[{ required: true, message: 'Chọn loại tài liệu' }]}>
          <Select options={toOptions(LOAI_TAI_LIEU)} />
        </Form.Item>
        <Form.Item
          name="file"
          label="Tệp văn bản (.txt, .md – UTF-8, tối đa 2 MB)"
          valuePropName="fileList"
          getValueFromEvent={(e: { fileList: UploadFile[] }) => e.fileList.slice(-1)}
          rules={[
            { required: true, message: 'Chọn tệp tài liệu' },
            {
              validator: (_, ds: UploadFile[] | undefined) =>
                (ds?.[0]?.size ?? 0) > KICH_THUOC_TOI_DA
                  ? Promise.reject(new Error('Tệp tối đa 2 MB'))
                  : Promise.resolve(),
            },
          ]}
        >
          <Upload accept=".txt,.md" maxCount={1} beforeUpload={() => false}>
            <Button icon={<UploadOutlined />}>Chọn tệp</Button>
          </Upload>
        </Form.Item>
      </Form>
    </Modal>
  )
}
