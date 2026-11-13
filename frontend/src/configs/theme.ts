import type { ThemeConfig } from 'antd'

/** Bảng màu chung (phong cách y tế: xanh ngọc đậm + nền aqua nhạt + màu pastel nhấn). */
export const MAU = {
  chinh: '#0f6b7a',
  chinhDam: '#0a4d5a',
  chu: '#12343b',
  chuPhu: '#5b7a80',
  nenAqua: '#e3f4f6',
  nenAquaDam: '#cdeef2',
  dao: '#fbe3d6',
  oaiHuong: '#ebe2fa',
  bacHa: '#dbf4e9',
  vang: '#fdf1cf',
} as const

export const theme: ThemeConfig = {
  cssVar: { key: 'tc' },
  token: {
    colorPrimary: MAU.chinh,
    colorInfo: MAU.chinh,
    colorLink: MAU.chinh,
    colorTextBase: MAU.chu,
    colorBgLayout: '#f3f8f9',
    borderRadius: 12,
    borderRadiusLG: 20,
    borderRadiusSM: 8,
    fontFamily: "'Be Vietnam Pro', 'Segoe UI', Roboto, Arial, sans-serif",
    controlHeight: 38,
  },
  components: {
    Button: { primaryShadow: 'none', defaultShadow: 'none', fontWeight: 500, controlHeightLG: 46 },
    Card: { headerFontSize: 16 },
    Layout: { headerBg: '#ffffff', bodyBg: '#f3f8f9', siderBg: '#ffffff' },
    Menu: { itemBorderRadius: 10, itemSelectedBg: MAU.nenAqua, itemSelectedColor: MAU.chinhDam },
    Tag: { borderRadiusSM: 999 },
  },
}
