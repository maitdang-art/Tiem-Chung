import { DeleteOutlined, PlusOutlined, UploadOutlined } from '@ant-design/icons'
import { useQuery } from '@tanstack/react-query'
import {
  App,
  Button,
  Col,
  Divider,
  Drawer,
  Flex,
  Form,
  Input,
  InputNumber,
  Row,
  Select,
  Spin,
  Switch,
  Typography,
  Upload,
  type UploadFile,
} from 'antd'
import { useEffect, useState } from 'react'
import { ANH_VACCINE } from '@/features/danh-muc/constants'
import { DON_VI_TINH, DUONG_DUNG, toOptions } from '@/constants/status'
import { useChuongTrinh, useHangSanXuat, useNhomBenh } from '@/features/danh-muc/hooks/use-danh-muc'
import { VACCINE_KEYS } from '@/features/danh-muc/hooks/use-vaccine'
import { useVaccineMutations } from '@/features/danh-muc/pages/quan-tri-vaccine/hooks/use-vaccine-mutations'
import vaccineService from '@/features/danh-muc/api/vaccine-service'
import type { LuuVaccineRequest } from '@/features/danh-muc/types/vaccine'
import { applyFormErrors } from '@/utils/error'
import { toUploadUrl } from '@/utils/upload'

interface Props {
  open: boolean
  /** null = thêm mới */
  maVaccine: string | null
  onClose: () => void
}

const MAC_DINH: Partial<LuuVaccineRequest> = {
  trangThai: true,
  gia: 0,
  dsMaNhomBenh: [],
  dsPhacDo: [{ khoangCachNgay: 0 }],
  donViTinh: 'BOM_TIEM',
  soLieuMoiDonVi: 1,
  lieuLuong: 0.5,
  duongDung: 'TIEM_BAP',
}

export function VaccineFormDrawer({ open, maVaccine, onClose }: Props) {
  const { message } = App.useApp()
  const [form] = Form.useForm<LuuVaccineRequest>()
  /** Ảnh mới chọn (chưa tải lên); null = giữ ảnh hiện tại. */
  const [anhMoi, setAnhMoi] = useState<UploadFile | null>(null)
  const { create, update, uploadHinhAnh } = useVaccineMutations()
  const hang = useHangSanXuat()
  const chuongTrinh = useChuongTrinh()
  const nhomBenh = useNhomBenh()

  const chiTiet = useQuery({
    queryKey: VACCINE_KEYS.quanTriDetail(maVaccine ?? ''),
    queryFn: async () => (await vaccineService.adminGetById(maVaccine!)).data,
    enabled: open && !!maVaccine,
  })

  useEffect(() => {
    if (!open) return
    form.resetFields()
    const v = chiTiet.data
    if (maVaccine && v) {
      form.setFieldsValue({ ...v, dsMaNhomBenh: v.dsNhomBenh.map((n) => n.maNhomBenh), dsPhacDo: v.dsPhacDo })
    }
  }, [open, maVaccine, chiTiet.data, form])

  const anhHienTai = maVaccine && chiTiet.data?.hinhAnh
  const dsAnh: UploadFile[] = anhMoi
    ? [anhMoi]
    : anhHienTai
      ? [{ uid: 'hien-tai', name: 'Ảnh hiện tại', status: 'done', url: toUploadUrl(anhHienTai) }]
      : []

  const dong = () => {
    setAnhMoi(null)
    onClose()
  }

  /** Kiểm tra ảnh ở trình duyệt; ảnh chỉ được gửi lên sau khi lưu vaccine. */
  const chonAnh = (file: File) => {
    if (!ANH_VACCINE.types.includes(file.type)) message.error('Chỉ nhận ảnh JPG, PNG hoặc WEBP.')
    else if (file.size > ANH_VACCINE.dungLuongToiDa) message.error('Ảnh tối đa 2MB.')
    else setAnhMoi({ uid: 'moi', name: file.name, status: 'done', originFileObj: file as UploadFile['originFileObj'] })
    return Upload.LIST_IGNORE
  }

  const taiAnhNeuCo = (id: string) => {
    const file = anhMoi?.originFileObj
    if (file) uploadHinhAnh.mutate({ id, file }, { onSettled: dong })
    else dong()
  }

  const onFinish = (data: LuuVaccineRequest) => {
    const onError = (e: unknown) => applyFormErrors(form, e)
    if (maVaccine) update.mutate({ id: maVaccine, data }, { onSuccess: () => taiAnhNeuCo(maVaccine), onError })
    else create.mutate(data, { onSuccess: (res) => taiAnhNeuCo(res.data), onError })
  }

  return (
    <Drawer
      open={open}
      size={760}
      title={maVaccine ? 'Cập nhật vaccine' : 'Thêm vaccine'}
      onClose={dong}
      destroyOnHidden
      extra={
        <Button
          type="primary"
          onClick={() => form.submit()}
          loading={create.isPending || update.isPending || uploadHinhAnh.isPending}
        >
          Lưu
        </Button>
      }
    >
      <Spin spinning={!!maVaccine && chiTiet.isLoading}>
        <Form form={form} layout="vertical" onFinish={onFinish} initialValues={MAC_DINH}>
          <Form.Item name="tenVaccine" label="Tên vaccine" rules={[{ required: true, message: 'Nhập tên vaccine' }]}>
            <Input />
          </Form.Item>
          <Row gutter={16}>
            <Col xs={24} md={12}>
              <Form.Item
                name="maHang"
                label="Hãng sản xuất"
                rules={[{ required: true, message: 'Chọn hãng sản xuất' }]}
              >
                <Select
                  showSearch={{ optionFilterProp: 'label' }}
                  loading={hang.isLoading}
                  options={hang.data?.map((h) => ({ value: h.maHang, label: h.tenHang }))}
                />
              </Form.Item>
            </Col>
            <Col xs={24} md={12}>
              <Form.Item
                name="maChuongTrinh"
                label="Chương trình"
                rules={[{ required: true, message: 'Chọn chương trình' }]}
              >
                <Select
                  loading={chuongTrinh.isLoading}
                  options={chuongTrinh.data?.map((c) => ({ value: c.maChuongTrinh, label: c.tenChuongTrinh }))}
                />
              </Form.Item>
            </Col>
            <Col xs={24} md={12}>
              <Form.Item name="nguonGoc" label="Nguồn gốc (nước sản xuất)">
                <Input />
              </Form.Item>
            </Col>
            <Col xs={24} md={12}>
              <Form.Item
                name="gia"
                label="Giá (đ)"
                tooltip="Vaccine thuộc chương trình miễn phí phải có giá 0"
                rules={[{ required: true }]}
              >
                <InputNumber
                  min={0}
                  step={1000}
                  style={{ width: '100%' }}
                  formatter={(v) => `${v}`.replace(/\B(?=(\d{3})+(?!\d))/g, '.')}
                />
              </Form.Item>
            </Col>
            <Col xs={12} md={8}>
              <Form.Item name="doTuoiTu" label="Tuổi từ (tháng)">
                <InputNumber min={0} max={1500} style={{ width: '100%' }} />
              </Form.Item>
            </Col>
            <Col xs={12} md={8}>
              <Form.Item name="doTuoiDen" label="Tuổi đến (tháng)" tooltip="Bỏ trống nếu không giới hạn">
                <InputNumber min={0} max={1500} style={{ width: '100%' }} />
              </Form.Item>
            </Col>
            <Col xs={24} md={8}>
              <Form.Item name="trangThai" label="Đang cung cấp" valuePropName="checked">
                <Switch />
              </Form.Item>
            </Col>
          </Row>
          <Divider titlePlacement="start">Quy cách & cách dùng</Divider>
          <Row gutter={16}>
            <Col xs={12} md={6}>
              <Form.Item
                name="donViTinh"
                label="Đơn vị tính"
                tooltip="Mặc định khi nhập lô vaccine"
                rules={[{ required: true }]}
              >
                <Select options={toOptions(DON_VI_TINH)} />
              </Form.Item>
            </Col>
            <Col xs={12} md={6}>
              <Form.Item
                name="soLieuMoiDonVi"
                label="Số liều mỗi đơn vị"
                rules={[{ required: true, message: 'Nhập số liều' }]}
              >
                <InputNumber min={1} max={100} precision={0} style={{ width: '100%' }} />
              </Form.Item>
            </Col>
            <Col xs={12} md={6}>
              <Form.Item name="lieuLuong" label="Liều lượng" rules={[{ required: true, message: 'Nhập liều lượng' }]}>
                <InputNumber min={0.01} max={10} step={0.1} precision={2} suffix="ml" style={{ width: '100%' }} />
              </Form.Item>
            </Col>
            <Col xs={12} md={6}>
              <Form.Item name="duongDung" label="Đường dùng" rules={[{ required: true }]}>
                <Select options={toOptions(DUONG_DUNG)} />
              </Form.Item>
            </Col>
          </Row>
          <Form.Item
            name="dsMaNhomBenh"
            label="Bệnh phòng ngừa"
            rules={[{ required: true, type: 'array', min: 1, message: 'Chọn ít nhất một bệnh' }]}
          >
            <Select
              mode="multiple"
              showSearch={{ optionFilterProp: 'label' }}
              loading={nhomBenh.isLoading}
              options={nhomBenh.data?.map((n) => ({ value: n.maNhomBenh, label: n.tenNhomBenh }))}
            />
          </Form.Item>
          <Form.Item name="moTa" label="Mô tả">
            <Input.TextArea rows={3} />
          </Form.Item>
          <Form.Item name="chongChiDinh" label="Chống chỉ định">
            <Input.TextArea rows={2} />
          </Form.Item>
          <Form.Item label="Ảnh minh họa" extra="JPG, PNG hoặc WEBP, tối đa 2MB. Ảnh được tải lên khi bấm Lưu.">
            <Upload
              listType="picture"
              accept={ANH_VACCINE.accept}
              maxCount={1}
              fileList={dsAnh}
              beforeUpload={chonAnh}
              showUploadList={{ showRemoveIcon: !!anhMoi }}
              onRemove={() => setAnhMoi(null)}
            >
              <Button icon={<UploadOutlined />}>Chọn ảnh</Button>
            </Upload>
          </Form.Item>

          <Divider titlePlacement="start">Phác đồ tiêm</Divider>
          <Typography.Paragraph type="secondary">
            Thứ tự dòng là thứ tự mũi; số mũi của vaccine bằng số dòng phác đồ. Khoảng cách tính từ mũi trước (mũi 1
            nhập 0).
          </Typography.Paragraph>
          <Form.List
            name="dsPhacDo"
            rules={[
              {
                validator: async (_, v) => {
                  if (!v?.length) throw new Error('Nhập ít nhất 1 mũi')
                },
              },
            ]}
          >
            {(fields, { add, remove }, { errors }) => (
              <Flex vertical gap={8}>
                {fields.map((field, i) => (
                  <Flex key={field.key} gap={8} align="flex-start">
                    <Typography.Text strong style={{ width: 56, paddingTop: 5 }}>
                      Mũi {i + 1}
                    </Typography.Text>
                    <Form.Item
                      name={[field.name, 'khoangCachNgay']}
                      rules={[{ required: true, message: 'Nhập số ngày' }]}
                      style={{ marginBottom: 0 }}
                    >
                      <InputNumber min={0} max={3650} suffix="ngày" style={{ width: 130 }} />
                    </Form.Item>
                    <Form.Item name={[field.name, 'doTuoiToiThieu']} style={{ marginBottom: 0 }}>
                      <InputNumber
                        min={0}
                        max={1500}
                        placeholder="Tuổi tối thiểu"
                        suffix="tháng"
                        style={{ width: 170 }}
                      />
                    </Form.Item>
                    <Form.Item name={[field.name, 'ghiChu']} style={{ marginBottom: 0, flex: 1 }}>
                      <Input placeholder="Ghi chú" />
                    </Form.Item>
                    <Button
                      type="text"
                      danger
                      icon={<DeleteOutlined />}
                      onClick={() => remove(field.name)}
                      disabled={fields.length === 1}
                    />
                  </Flex>
                ))}
                <Form.ErrorList errors={errors} />
                <Button type="dashed" icon={<PlusOutlined />} onClick={() => add({ khoangCachNgay: 30 })}>
                  Thêm mũi
                </Button>
              </Flex>
            )}
          </Form.List>
        </Form>
      </Spin>
    </Drawer>
  )
}
