import axios from "axios";
export function errorMessage(error:unknown){if(axios.isAxiosError(error)) return error.response?.data?.message ?? "Request failed.";return error instanceof Error?error.message:"Unexpected error."}
