import { DeleteOutlined, EditOutlined, PlusOutlined } from '@ant-design/icons'
import { App, Button, Form, Input, Modal, Space, Switch, Table, type TableColumnsType } from 'antd'
import { useEffect, useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { PhuongXaSelect } from '@/features/danh-muc/components/phuong-xa-select'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { DANH_MUC_KEYS, useCoSoQuanTri } from '@/features/danh-muc/hooks/use-danh-muc'
import coSoService from '@/features/danh-muc/api/co-so-service'
import type { CoSo, LuuCoSoRequest } from '@/features/danh-muc/types/danh-muc'
import { applyFormErrors } from '@/utils/error'

type ModalState = { open: false } | { open: true; coSo: CoSo | null }

export default function AdminCoSoPage() {
  const { modal } = App.useApp()
  const [form] = Form.useForm<LuuCoSoRequest>()
  const [state, setState] = useState<ModalState>({ open: false })
  const { data, isLoading } = useCoSoQuanTri()
  const dangSua = state.open ? state.coSo : null

  // DANH_MUC_KEYS.coSo là tiền tố của cả danh sách công khai và danh sách quản trị
  const invalidateQueries = [DANH_MUC_KEYS.coSo]
  const create = useBaseMutation({ mutationFn: (d: LuuCoSoRequest) => coSoService.create(d), invalidateQueries })
  const update = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: LuuCoSoRequest }) => coSoService.update(id, data),
    invalidateQueries,
  })
  const setTrangThai = useBaseMutation({
    mutationFn: ({ id, trangThai }: { id: string; trangThai: boolean }) => coSoService.setTrangThai(id, trangThai),
    invalidateQueries,
  })
  const remove = useBaseMutation({ mutationFn: (id: string) => coSoService.delete(id), invalidateQueries })

  useEffect(() => {
    if (!state.open) return
    form.resetFields()
    if (state.coSo) form.setFieldsValue(state.coSo)
  }, [state, form])

  const dong = () => setState({ open: false })

  const onFinish = (data: LuuCoSoRequest) => {
    const callbacks = { onSuccess: dong, onError: (e: unknown) => applyFormErrors(form, e) }
    if (dangSua) update.mutate({ id: dangSua.maCoSo, data }, callbacks)
    else create.mutate(data, callbacks)
  }

  const xacNhanXoa = (c: CoSo) =>
    modal.confirm({
      title: `Xóa ${c.tenCoSo}?`,
      content:
        'Chỉ xóa được cơ sở chưa có nhân viên, khung giờ, kho hay phiếu đăng ký. Cơ sở đã hoạt động hãy tắt trạng thái.',
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => remove.mutateAsync(c.maCoSo),
    })

  const columns: TableColumnsType<CoSo> = [
    { title: 'Tên cơ sở', dataIndex: 'tenCoSo' },
    { title: 'Địa chỉ', dataIndex: 'diaChi', responsive: ['md'] },
    { title: 'Phường/xã', dataIndex: 'tenPhuongXa', width: 150 },
    { title: 'Điện thoại', dataIndex: 'soDienThoai', width: 130, responsive: ['lg'] },
    { title: 'Giờ làm việc', dataIndex: 'gioLamViec', responsive: ['xl'] },
    {
      title: 'Hoạt động',
      dataIndex: 'trangThai',
      width: 100,
      align: 'center',
      render: (trangThai: boolean, c) => (
        <Switch checked={trangThai} onChange={(checked) => setTrangThai.mutate({ id: c.maCoSo, trangThai: checked })} />
      ),
    },
    {
      title: '',
      key: 'actions',
      width: 100,
      render: (_, c) => (
        <Space>
          <Button type="text" icon={<EditOutlined />} onClick={() => setState({ open: true, coSo: c })} />
          <Button type="text" danger icon={<DeleteOutlined />} onClick={() => xacNhanXoa(c)} />
        </Space>
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Cơ sở y tế"
        description="Trung tâm tiêm chủng và trạm y tế phường. Cơ sở ngừng hoạt động không hiển thị cho người dân."
        extra={
          <Button type="primary" icon={<PlusOutlined />} onClick={() => setState({ open: true, coSo: null })}>
            Thêm cơ sở
          </Button>
        }
      />
      <Table rowKey="maCoSo" columns={columns} dataSource={data} loading={isLoading} pagination={false} />
      <Modal
        open={state.open}
        title={dangSua ? 'Cập nhật cơ sở y tế' : 'Thêm cơ sở y tế'}
        okText="Lưu"
        onOk={() => form.submit()}
        onCancel={dong}
        confirmLoading={create.isPending || update.isPending}
        destroyOnHidden
      >
        <Form form={form} layout="vertical" onFinish={onFinish}>
          <Form.Item name="tenCoSo" label="Tên cơ sở" rules={[{ required: true, message: 'Nhập tên cơ sở' }]}>
            <Input />
          </Form.Item>
          <Form.Item name="diaChi" label="Địa chỉ" rules={[{ required: true, message: 'Nhập địa chỉ' }]}>
            <Input />
          </Form.Item>
          <Form.Item
            name="maPhuongXa"
            label="Phường/xã"
            extra="Trạm y tế: đây là địa bàn quản lý tiêm chủng mở rộng của trạm."
            rules={[{ required: true, message: 'Chọn phường/xã' }]}
          >
            <PhuongXaSelect />
          </Form.Item>
          <Form.Item
            name="soDienThoai"
            label="Số điện thoại"
            rules={[{ pattern: /^0\d{9,10}$/, message: 'Gồm 10–11 số, bắt đầu bằng 0' }]}
          >
            <Input />
          </Form.Item>
          <Form.Item name="gioLamViec" label="Giờ làm việc">
            <Input placeholder="7h30–17h00, Thứ 2 – Chủ nhật" />
          </Form.Item>
        </Form>
      </Modal>
    </>
  )
}
