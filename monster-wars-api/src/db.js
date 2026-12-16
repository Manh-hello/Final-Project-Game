import { PrismaClient, Prisma } from '@prisma/client';

// JSON hóa BigInt / Decimal thành number để Unity (JsonUtility) đọc được.
BigInt.prototype.toJSON = function () { return Number(this); };
Prisma.Decimal.prototype.toJSON = function () { return this.toNumber(); };

export const prisma = new PrismaClient();
export { Prisma };
