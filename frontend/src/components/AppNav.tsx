"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";

export const AppNav = () => {
  const pathname = usePathname();
  const isBooks = pathname === "/";
  const isLoans = pathname.startsWith("/loans");

  return (
    <nav className="app-nav">
      <span className="app-nav__brand">
        Book<span className="app-nav__brand-mark">Lending</span>
      </span>
      <div className="app-nav__links">
        <Link
          className={
            isBooks ? "app-nav__link app-nav__link--active" : "app-nav__link"
          }
          href="/"
          aria-current={isBooks ? "page" : undefined}
        >
          Books
        </Link>
        <Link
          className={
            isLoans ? "app-nav__link app-nav__link--active" : "app-nav__link"
          }
          href="/loans"
          aria-current={isLoans ? "page" : undefined}
        >
          My Loans
        </Link>
      </div>
    </nav>
  );
};
