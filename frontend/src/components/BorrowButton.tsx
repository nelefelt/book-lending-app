"use client";

import { useBorrowBook } from "@/hooks/useBorrowBook";
import { useRouter } from "next/navigation";

export const BorrowButton = ({ bookId }: { bookId: number }) => {
  const router = useRouter();
  const { mutate, isPending, isError } = useBorrowBook();

  return (
    <div className="action">
      <button
        className="button button--primary"
        type="button"
        disabled={isPending}
        onClick={() =>
          mutate(bookId, {
            onSuccess: () => {
              router.refresh();
            },
          })
        }
      >
        {isPending ? "Borrowing..." : "Borrow"}
      </button>
      {isError && <p className="action__error">Could not borrow this book.</p>}
    </div>
  );
};
