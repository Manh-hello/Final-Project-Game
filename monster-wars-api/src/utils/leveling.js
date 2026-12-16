export const MAX_PET_LEVEL = 100;
export const MAX_SKILL_LEVEL = 10;

// EXP cần để lên cấp kế tiếp: 100, 150, 200, ...
export const expToNext = (level) => 100 + (level - 1) * 50;

// Hạng hiển thị: Đồng/Bạc/Vàng/Bạch Kim/Kim Cương, mỗi bậc 3 phân hạng (III -> I), mỗi phân hạng 100 điểm
const TIERS = ['Đồng', 'Bạc', 'Vàng', 'Bạch Kim', 'Kim Cương'];
const ROMAN = ['III', 'II', 'I'];
export function rankLabel(points) {
  const tier = Math.min(Math.floor(points / 300), TIERS.length - 1);
  if (tier === TIERS.length - 1 && points >= (TIERS.length - 1) * 300 + 300) return `${TIERS[tier]} I`;
  const div = Math.min(Math.floor((points % 300) / 100), 2);
  return `${TIERS[tier]} ${ROMAN[div]}`;
}
