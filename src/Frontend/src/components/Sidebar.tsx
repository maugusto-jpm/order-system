export default function Sidebar() {
  return (
    <div className="d-flex flex-column bg-primary text-white" style={{ width: '250px', minHeight: '100vh' }}>
      <div className="p-3 border-bottom border-light border-opacity-25">
        <h4 className="mb-0">
          <i className="bi bi-box-seam me-2"></i>
          Order System
        </h4>
      </div>

      <nav className="flex-grow-1 p-3">
        <ul className="nav nav-pills flex-column">
          <li className="nav-item mb-2">
            <a href="/pedidos" className="nav-link text-white d-flex align-items-center active">
              <i className="bi bi-box me-2"></i>
              Pedidos
            </a>
          </li>
        </ul>
      </nav>

    </div>
  );
}