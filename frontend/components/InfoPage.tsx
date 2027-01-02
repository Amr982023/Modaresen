import Header from "./Header";
import Footer from "./Footer";

/** The shell every static information page uses: header, a readable column, footer. */
export default function InfoPage({
  title,
  lead,
  children,
}: {
  title: string;
  lead: string;
  children: React.ReactNode;
}) {
  return (
    <>
      <Header active="teachers" />
      <main className="container info-page">
        <h1>{title}</h1>
        <p className="lead">{lead}</p>
        {children}
      </main>
      <Footer />
    </>
  );
}
