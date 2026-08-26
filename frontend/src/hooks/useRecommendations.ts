"use client";

import { useQuery } from "@tanstack/react-query";
import { getRecommendations } from "@/services/booksApi";

export const useRecommendations = (bookId: number) => {
  return useQuery({
    queryKey: ["recommendations", bookId],
    queryFn: () => getRecommendations(bookId),
  });
};
