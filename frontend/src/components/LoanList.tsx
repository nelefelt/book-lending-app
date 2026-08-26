import { ReturnLoanButton } from "@/components/ReturnLoanButton";
import type { Loan } from "@/types/Loan";
import { formatDate } from "@/utils/formatDate";

export const LoanList = ({ loans }: { loans: Loan[] }) => {
  return (
    <ul className="card-list loan-list">
      {loans.map((loan) => (
        <li
          className={loan.returnedAt === null ? "card" : "card loan--returned"}
          key={loan.id}
        >
          <p className="card__title">{loan.bookTitle}</p>
          <div className="loan__dates">
            <p>Borrowed at: {formatDate(loan.borrowedAt)}</p>
            {loan.returnedAt !== null && (
              <p>Returned at: {formatDate(loan.returnedAt)}</p>
            )}
          </div>
          <p
            className={
              loan.returnedAt === null
                ? "status status--active"
                : "status status--returned"
            }
          >
            {loan.returnedAt === null ? "Active" : "Returned"}
          </p>
          <div className="card__actions">
            {loan.returnedAt === null && (
              <ReturnLoanButton loanId={loan.id} />
            )}
          </div>
        </li>
      ))}
    </ul>
  );
};
