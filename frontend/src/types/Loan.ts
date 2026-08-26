export type Loan = {
  id: number;
  bookId: number;
  bookTitle: string;
  bookCopyId: number;
  borrowedAt: string;
  returnedAt: string | null;
};
