import type { BookRanking } from "@/types/BookRanking";

export const BookRankingList = ({ books }: { books: BookRanking[] }) => {
  return (
    <ol className="ranking">
      {books.map((book) => (
        <li className="ranking__item" key={book.bookId}>
          <p className="ranking__title">{book.title}</p>
          <p className="ranking__author">{book.author}</p>
        </li>
      ))}
    </ol>
  );
};
