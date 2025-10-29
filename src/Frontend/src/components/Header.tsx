interface HeaderProps {
  title: string;
  onNewOrder?: () => void;
}

export default function Header({ title, onNewOrder }: HeaderProps) {
  return (
    <header className="bg-white shadow-sm border-bottom p-3">
      <div className="d-flex justify-content-between align-items-center">
        <div>
          <h2 className="mb-0 text-dark">{title}</h2>
        </div>

        <div className="d-flex align-items-center gap-3">
          {onNewOrder && (
            <button
              className="btn btn-primary d-flex align-items-center"
              onClick={onNewOrder}
            >
              <i className="bi bi-plus-circle me-2"></i>
              Novo Pedido
            </button>
          )}
        </div>
      </div>
    </header>
  );
}