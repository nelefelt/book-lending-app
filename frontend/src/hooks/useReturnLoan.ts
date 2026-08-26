"use client";

import { useMutation } from "@tanstack/react-query";
import { returnLoan } from "@/services/loansApi";

export const useReturnLoan = () => {
  return useMutation({
    mutationFn: returnLoan,
  });
};
