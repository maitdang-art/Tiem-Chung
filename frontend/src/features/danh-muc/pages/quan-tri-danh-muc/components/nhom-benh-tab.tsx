import { DeleteOutlined, EditOutlined, PlusOutlined } from '@ant-design/icons'
import { App, Button, Flex, Form, Input, Modal, Space, Table, type TableColumnsType } from 'antd'
import { useEffect, useState } from 'react'
import { useNhomBenh } from '@/features/danh-muc/hooks/use-danh-muc'
import { useNhomBenhMutations } from '@/features/danh-muc/pages/quan-tri-danh-muc/hooks/use-danh-muc-mutations'
import type { LuuNhomBenhRequest, NhomBenh } from '@/features/danh-muc/types/danh-muc'
import { applyFormErrors } from '@/utils/error'

type ModalState = { open: false } | { open: true; nhomBenh: NhomBenh | null }

export function NhomBenhTab() {
  const { modal } = App.useApp()
  const [form] = Form.useForm<LuuNhomBenhRequest>()
  const [state, setState] = useState<ModalState>({ open: false })
  const { data, isLoading } = useNhomBenh()
  const { create, update, remove } = useNhomBenhMutations()
  const dangSua = state.open ? state.nhomBenh : null

  useEffect(() => {
    if (!state.open) return
    form.resetFields()
    if (state.nhomBenh) form.setFieldsValue(state.nhomBenh)
  }, [state, form])

  const dong = () => setState({ open: false })

  const onFinish = (data: LuuNhomBenhRequest) => {
    const callbacks = { onSuccess: dong, onError: (e: unknown) => applyFormErrors(form, e) }
    if (dangSua) update.mutate({ id: dangSua.maNhomBenh, data }, callbacks)
    else create.mutate(data, callbacks)
  }

  const xacNhanXoa = (n: NhomBenh) =>
    modal.confirm({
      title: `Xóa nhóm bệnh ${n.tenNhomBenh}?`,
      content: 'Chỉ xóa được nhóm bệnh chưa gắn với vaccine nào.',
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => remove.mutateAsync(n.maNhomBenh),
    })

  const columns: TableColumnsType<NhomBenh> = [
    { title: 'Tên bệnh', dataIndex: 'tenNhomBenh', width: 220 },
    { title: 'Mô tả', dataIndex: 'moTa', responsive: ['md'] },
    { title: 'Số vaccine', dataIndex: 'soVaccine', width: 120, align: 'center' },
    {
      title: '',
      key: 'actions',
      width: 100,
      render: (_, n) => (
        <Space>
          <Button type="text" icon={<EditOutlined />} onClick={() => setState({ open: true, nhomBenh: n })} />
          <Button
            type="text"
            danger
            icon={<DeleteOutlined />}
            disabled={n.soVaccine > 0}
            onClick={() => xacNhanXoa(n)}
          />
        </Space>
      ),
    },
  ]

  return (
    <>
      <Flex justify="flex-end" style={{ marginBottom: 12 }}>
        <Button type="primary" icon={<PlusOutlined />} onClick={() => setState({ open: true, nhomBenh: null })}>
          Thêm nhóm bệnh
        </Button>
      </Flex>
      <Table
        rowKey="maNhomBenh"
        columns={columns}
        dataSource={data}
        loading={isLoading}
        pagination={{ pageSize: 15 }}
      />
      <Modal
        open={state.open}
        title={dangSua ? 'Cập nhật nhóm bệnh' : 'Thêm nhóm bệnh'}
        okText="Lưu"
        onOk={() => form.submit()}
        onCancel={dong}
        confirmLoading={create.isPending || update.isPending}
        destroyOnHidden
      >
        <Form form={form} layout="vertical" onFinish={onFinish}>
          <Form.Item name="tenNhomBenh" label="Tên bệnh" rules={[{ required: true, message: 'Nhập tên bệnh' }]}>
            <Input />
          </Form.Item>
          <Form.Item name="moTa" label="Mô tả">
            <Input.TextArea rows={3} />
          </Form.Item>
        </Form>
      </Modal>
    </>
  )
}
