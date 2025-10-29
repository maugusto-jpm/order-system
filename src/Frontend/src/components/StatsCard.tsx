interface StatsCardProps {
  title: string;
  value: string | number;
  icon: string;
  color: 'primary' | 'success' | 'warning' | 'info';
  trend?: {
    value: number;
    isPositive: boolean;
  };
}

export default function StatsCard({ title, value, icon, color, trend }: StatsCardProps) {
  return (
    <div className="card h-100 border-0 shadow-sm">
      <div className="card-body">
        <div className="d-flex justify-content-between align-items-start">
          <div>
            <p className="card-text text-muted mb-1">{title}</p>
            <h4 className="card-title mb-0">{value}</h4>
            {trend && (
              <small className={`text-${trend.isPositive ? 'success' : 'danger'}`}>
                <i className={`bi bi-arrow-${trend.isPositive ? 'up' : 'down'} me-1`}></i>
                {Math.abs(trend.value)}%
              </small>
            )}
          </div>
          <div className={`bg-${color} bg-opacity-10 rounded-3 p-3`}>
            <i className={`bi ${icon} text-${color} fs-4`}></i>
          </div>
        </div>
      </div>
    </div>
  );
}