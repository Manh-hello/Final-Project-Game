export class HttpError extends Error {
  constructor(status, code, message) {
    super(message || code);
    this.status = status;
    this.code = code;
  }
}
export const badRequest = (code, msg) => new HttpError(400, code, msg);
export const unauthorized = (code = 'UNAUTHORIZED', msg = 'Chưa đăng nhập') => new HttpError(401, code, msg);
export const forbidden = (code = 'FORBIDDEN', msg = 'Không có quyền') => new HttpError(403, code, msg);
export const notFound = (code = 'NOT_FOUND', msg = 'Không tìm thấy') => new HttpError(404, code, msg);
export const conflict = (code, msg) => new HttpError(409, code, msg);
