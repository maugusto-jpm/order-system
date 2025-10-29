import Sidebar from './Sidebar';
import Header from './Header';

interface LayoutProps {
  children: React.ReactNode;
  title?: string;
  onNewOrder?: () => void;
}

export default function Layout({ children, title = "Dashboard", onNewOrder }: LayoutProps) {
  return (
    <div className="d-flex bg-light" style={{ minHeight: '100vh' }}>
      <Sidebar />
      
      <main className="flex-grow-1 d-flex flex-column">
        <Header title={title} onNewOrder={onNewOrder} />
        <section className="flex-grow-1 p-4">
          {children}
        </section>
      </main>
    </div>
  );
}