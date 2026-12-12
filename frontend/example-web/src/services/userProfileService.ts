import type {
  ApiValidationProblem,
  CreateUserProfileRequest,
} from "../types/userProfile";

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL || "http://localhost:5011";

export async function createUserProfile(
  payload: CreateUserProfileRequest,
): Promise<{ id?: string; raw: unknown }> {
  const response = await fetch(`${API_BASE_URL}/api/UserProfiles`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(payload),
  });

  const text = await response.text();
  const data = text ? JSON.parse(text) : null;

  if (!response.ok) {
    const problem = (data ?? {}) as ApiValidationProblem;
    const validationMessages = problem.errors
      ? Object.values(problem.errors).flat()
      : [];

    const message =
      validationMessages[0] ||
      problem.detail ||
      problem.message ||
      problem.title ||
      `Request failed with status ${response.status}`;

    throw new Error(message);
  }

  return {
    id: typeof data === "string" ? data : data?.id,
    raw: data,
  };
}
