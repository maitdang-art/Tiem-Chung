import { describe, expect, it } from 'vitest'
import { PATHS, toPath } from '../paths'

describe('toPath', () => {
  it('thay tham số trong đường dẫn', () => {
    expect(toPath(PATHS.HO_SO_CHI_TIET, { id: 'ND-00001-H02' })).toBe('/ho-so/ND-00001-H02')
  })

  it('mã khóa chính có ký tự đặc biệt được mã hóa an toàn cho URL', () => {
    expect(toPath(PATHS.PHIEU_CHI_TIET, { id: 'PDK DV/1' })).toBe('/phieu-cua-toi/PDK%20DV%2F1')
  })
})

describe('PATHS', () => {
  it('không có hai trang trùng đường dẫn', () => {
    const ds = Object.values(PATHS)
    expect(new Set(ds).size).toBe(ds.length)
  })
})
