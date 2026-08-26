"use client";

import { BookRecommendations } from "@/components/BookRecommendations";
import { useState } from "react";

export const BookDetails = ({
  bookId,
  estimatedReadingDays,
}: {
  bookId: number;
  estimatedReadingDays: number | null;
}) => {
  const [isExpanded, setIsExpanded] = useState(false);

  return (
    <div className="details">
      {isExpanded && (
        <div className="details__panel">
          <p className="details__estimate">
            {estimatedReadingDays === null
              ? "No reading estimate yet."
              : `Estimated reading time: ~${estimatedReadingDays} days`}
          </p>
          <BookRecommendations bookId={bookId} />
        </div>
      )}
      <button
        className="button button--quiet"
        type="button"
        aria-expanded={isExpanded}
        onClick={() => setIsExpanded((open) => !open)}
      >
        {isExpanded ? "Less info" : "More info"}
      </button>
    </div>
  );
};
