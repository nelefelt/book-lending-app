import type { Loan } from "@/types/Loan";

const API_BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL;

if (!API_BASE_URL) {
  throw new Error("NEXT_PUBLIC_API_BASE_URL is not set");
}

export const getLoans = async (): Promise<Loan[]> => {
  const response = await fetch(`${API_BASE_URL}/api/loans`);

  if (!response.ok) {
    throw new Error("Failed to fetch loans");
  }

  return (await response.json()) as Loan[];
};

export const returnLoan = async (loanId: number): Promise<Loan> => {
  const response = await fetch(`${API_BASE_URL}/api/loans/${loanId}/return`, {
    method: "POST",
  });

  if (!response.ok) {
    throw new Error("Failed to return loan");
  }

  return (await response.json()) as Loan;
};
