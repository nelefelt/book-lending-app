"use client";

import { useRecommendations } from "@/hooks/useRecommendations";

export const BookRecommendations = ({ bookId }: { bookId: number }) => {
  const { data, isPending, isError } = useRecommendations(bookId);

  if (isPending) {
    return <p className="recommendations__status">Loading recommendations...</p>;
  }

  if (isError) {
    return (
      <p className="recommendations__status recommendations__status--error">
        Failed to load recommendations
      </p>
    );
  }

  if (!data || data.length === 0) {
    return <p className="recommendations__status">No recommendations yet.</p>;
  }

  return (
    <section>
      <p className="recommendations__label">Readers also borrowed:</p>
      <ul className="recommendations__list">
        {data.map((book) => (
          <li className="recommendations__item" key={book.bookId}>
            {book.title}
          </li>
        ))}
      </ul>
    </section>
  );
};
