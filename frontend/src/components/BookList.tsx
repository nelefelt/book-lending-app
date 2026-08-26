import { BookDetails } from "@/components/BookDetails";
import { BorrowButton } from "@/components/BorrowButton";
import type { Book } from "@/types/Book";

export const BookList = ({ books }: { books: Book[] }) => {
  return (
    <ul className="card-list book-list">
      {books.map((book) => (
        <li className="card" key={book.id}>
          <p className="card__title">{book.title}</p>
          <p className="card__meta">{book.author}</p>
          <p
            className={
              book.availableCopies === 0
                ? "card__availability card__availability--unavailable"
                : "card__availability card__availability--available"
            }
          >
            {book.availableCopies === 0
              ? "Unavailable"
              : `${book.availableCopies} of ${book.totalCopies} available`}
          </p>
          <div className="card__actions">
            {book.availableCopies > 0 && (
              <BorrowButton bookId={book.id} />
            )}
          </div>
          <BookDetails
            bookId={book.id}
            estimatedReadingDays={book.estimatedReadingDays}
          />
        </li>
      ))}
    </ul>
  );
};
