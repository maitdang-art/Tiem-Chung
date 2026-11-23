import { DeleteOutlined, EditOutlined, PlusOutlined } from '@ant-design/icons'
import { App, Button, Flex, Form, Input, Modal, Space, Table, type TableColumnsType } from 'antd'
import { useEffect, useState } from 'react'
import { useHangSanXuat } from '@/features/danh-muc/hooks/use-danh-muc'
import { useHangMutations } from '@/features/danh-muc/pages/quan-tri-danh-muc/hooks/use-danh-muc-mutations'
import type { HangSanXuat, LuuHangSanXuatRequest } from '@/features/danh-muc/types/danh-muc'
import { applyFormErrors } from '@/utils/error'

type ModalState = { open: false } | { open: true; hang: HangSanXuat | null }

export function HangTab() {
  const { modal } = App.useApp()
  const [form] = Form.useForm<LuuHangSanXuatRequest>()
  const [state, setState] = useState<ModalState>({ open: false })
  const { data, isLoading } = useHangSanXuat()
  const { create, update, remove } = useHangMutations()
  const dangSua = state.open ? state.hang : null

  useEffect(() => {
    if (!state.open) return
    form.resetFields()
    if (state.hang) form.setFieldsValue(state.hang)
  }, [state, form])

  const dong = () => setState({ open: false })

  const onFinish = (data: LuuHangSanXuatRequest) => {
    const callbacks = { onSuccess: dong, onError: (e: unknown) => applyFormErrors(form, e) }
    if (dangSua) update.mutate({ id: dangSua.maHang, data }, callbacks)
    else create.mutate(data, callbacks)
  }

  const xacNhanXoa = (h: HangSanXuat) =>
    modal.confirm({
      title: `Xóa hãng ${h.tenHang}?`,
      content: 'Chỉ xóa được hãng chưa có vaccine trong danh mục.',
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => remove.mutateAsync(h.maHang),
    })

  const columns: TableColumnsType<HangSanXuat> = [
    { title: 'Tên hãng', dataIndex: 'tenHang' },
    { title: 'Quốc gia', dataIndex: 'quocGia', width: 200 },
    { title: 'Số vaccine', dataIndex: 'soVaccine', width: 120, align: 'center' },
    {
      title: '',
      key: 'actions',
      width: 100,
      render: (_, h) => (
        <Space>
          <Button type="text" icon={<EditOutlined />} onClick={() => setState({ open: true, hang: h })} />
          <Button
            type="text"
            danger
            icon={<DeleteOutlined />}
            disabled={h.soVaccine > 0}
            onClick={() => xacNhanXoa(h)}
          />
        </Space>
      ),
    },
  ]

  return (
    <>
      <Flex justify="flex-end" style={{ marginBottom: 12 }}>
        <Button type="primary" icon={<PlusOutlined />} onClick={() => setState({ open: true, hang: null })}>
          Thêm hãng
        </Button>
      </Flex>
      <Table rowKey="maHang" columns={columns} dataSource={data} loading={isLoading} pagination={{ pageSize: 15 }} />
      <Modal
        open={state.open}
        title={dangSua ? 'Cập nhật hãng sản xuất' : 'Thêm hãng sản xuất'}
        okText="Lưu"
        onOk={() => form.submit()}
        onCancel={dong}
        confirmLoading={create.isPending || update.isPending}
        destroyOnHidden
      >
        <Form form={form} layout="vertical" onFinish={onFinish}>
          <Form.Item name="tenHang" label="Tên hãng" rules={[{ required: true, message: 'Nhập tên hãng' }]}>
            <Input />
          </Form.Item>
          <Form.Item name="quocGia" label="Quốc gia">
            <Input />
          </Form.Item>
        </Form>
      </Modal>
    </>
  )
}
