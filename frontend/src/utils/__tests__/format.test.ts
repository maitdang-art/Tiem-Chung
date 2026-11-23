import { describe, expect, it } from 'vitest'
import { formatDoTuoi, formatGio, formatLieuLuong, formatTien, formatTuoi, khongDau } from '../format'

describe('formatTien', () => {
  it('0 đồng là miễn phí (vaccine tiêm chủng mở rộng)', () => {
    expect(formatTien(0)).toBe('Miễn phí')
  })

  it('định dạng tiền Việt Nam có dấu chấm ngăn cách', () => {
    expect(formatTien(1_098_000)).toBe('1.098.000 đ')
  })

  it('không có giá trị thì trả chuỗi rỗng', () => {
    expect(formatTien(null)).toBe('')
    expect(formatTien(undefined)).toBe('')
  })
})

describe('formatTuoi', () => {
  it.each([
    [0, 'Dưới 1 tháng'],
    [5, '5 tháng'],
    [23, '23 tháng'],
    [27, '2 tuổi 3 tháng'],
    [24, '2 tuổi'],
    [75, '6 tuổi'],
    [360, '30 tuổi'],
  ])('%i tháng → "%s"', (thang, ketQua) => {
    expect(formatTuoi(thang)).toBe(ketQua)
  })
})

describe('formatDoTuoi', () => {
  it.each([
    [null, null, 'Mọi lứa tuổi'],
    [9, null, 'Từ 9 tháng'],
    [0, 72, 'Đến 6 tuổi'],
    [null, 12, 'Đến 12 tháng'],
    [2, 24, '2 tháng – 2 tuổi'],
  ])('từ %s đến %s → "%s"', (tu, den, ketQua) => {
    expect(formatDoTuoi(tu, den)).toBe(ketQua)
  })
})

describe('formatGio, formatLieuLuong', () => {
  it('cắt giây của TimeOnly', () => {
    expect(formatGio('07:30:00')).toBe('07:30')
  })

  it('thể tích một liều có đơn vị ml, bỏ số 0 thừa', () => {
    expect(formatLieuLuong(0.5)).toBe('0.5 ml')
    expect(formatLieuLuong(null)).toBe('')
  })
})

describe('khongDau', () => {
  it('bỏ dấu và chữ đ để tìm kiếm không dấu', () => {
    expect(khongDau('Phường Hải Châu')).toBe('phuong hai chau')
    expect(khongDau('Đặc khu Hoàng Sa')).toBe('dac khu hoang sa')
    expect(khongDau('Xã Hòa Vang')).toContain('hoa vang')
  })
})
