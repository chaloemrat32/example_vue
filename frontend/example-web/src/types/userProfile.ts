export interface CreateUserProfileRequest {
  firstName: string;
  lastName: string;
  birthDay: string;
  email: string;
  phone?: string;
  occupation?: string;
  profileImg?: string;
  sex: string;
}

export interface ApiValidationProblem {
  title?: string;
  status?: number;
  errors?: Record<string, string[]>;
  detail?: string;
  message?: string;
}
