"use client";

import { useReturnLoan } from "@/hooks/useReturnLoan";
import { useRouter } from "next/navigation";

export const ReturnLoanButton = ({ loanId }: { loanId: number }) => {
  const router = useRouter();
  const { mutate, isPending, isError } = useReturnLoan();

  return (
    <div className="action">
      <button
        className="button button--primary"
        type="button"
        disabled={isPending}
        onClick={() =>
          mutate(loanId, {
            onSuccess: () => {
              router.refresh();
            },
          })
        }
      >
        {isPending ? "Returning..." : "Return"}
      </button>
      {isError && <p className="action__error">Could not return this loan.</p>}
    </div>
  );
};
