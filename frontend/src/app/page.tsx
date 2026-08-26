import { BookList } from "@/components/BookList";
import { PopularBooks } from "@/components/PopularBooks";
import { getBooks } from "@/services/booksApi";

const Home = async () => {
  const books = await getBooks();

  return (
    <main className="page">
      <PopularBooks />
      <section>
        <h2 className="section__title">Browse books</h2>
        <BookList books={books} />
      </section>
    </main>
  );
};

export default Home;
