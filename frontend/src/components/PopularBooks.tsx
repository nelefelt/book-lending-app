import { getPopularBooks } from "@/services/booksApi";
import { BookRankingList } from "@/components/BookRankingList";

export const PopularBooks = async () => {
  const books = await getPopularBooks();

  return (
    <section>
      <h2 className="section__title">Popular right now</h2>
      <BookRankingList books={books} />
    </section>
  );
};
