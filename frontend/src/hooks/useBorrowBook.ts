"use client";

import { useMutation } from "@tanstack/react-query";
import { borrowBook } from "@/services/booksApi";

export const useBorrowBook = () => {
  return useMutation({
    mutationFn: borrowBook,
  });
};
