export type Book = {
  id: number;
  title: string;
  author: string;
  totalCopies: number;
  availableCopies: number;
  borrowedCopies: number;
  estimatedReadingDays: number | null;
};
