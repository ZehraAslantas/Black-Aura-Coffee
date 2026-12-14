export interface User{
    id: number;
    firstName: string;
    lastName: string;
    email: string;
    phone: string;
    role: string;
}
export interface LoginRequest{
    phone: string;
    password: string;
}
export interface LoginResponse{
    token: string;
    expiresAt: string;
    user: User;
    mustChangePassword: boolean;
}
export interface RegisterRequest{
    firstName: string;
    lastName: string;
    email: string;
    phone: string;
    password: string;
}
export interface ChangePasswordRequest{
    currentPassword: string;
    newPassword: string;
}
export interface ForgotPasswordRequest{
    email: string;
}
export interface ResetPasswordWithTokenRequest{
    token: string;
    newPassword: string;
}
export interface MessageResponse {
    message: string;
}