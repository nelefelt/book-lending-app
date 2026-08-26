import { LoanList } from "@/components/LoanList";
import { getLoans } from "@/services/loansApi";

const LoansPage = async () => {
  const loans = await getLoans();

  return (
    <main className="page">
      <section>
        <h2 className="section__title">My loans</h2>
        <LoanList loans={loans} />
      </section>
    </main>
  );
};

export default LoansPage;
