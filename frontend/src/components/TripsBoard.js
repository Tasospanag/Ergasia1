export default function TripsBoard({
  trips,
  editingId,
  onEdit,
  onDelete
}) {
  if (trips.length === 0) {
    return (
      <div className="empty-state">
        <h3>No trips found</h3>
        <p>Start by creating a new travel plan from the panel on the right.</p>
      </div>
    );
  }

  const statusClass = status => {
    switch (status) {
      case "Booked":
        return "status-badge booked";
      case "Completed":
        return "status-badge completed";
      default:
        return "status-badge planned";
    }
  };

  return (
    <div className="trips-grid">
      {trips.map(trip => (
        <article
          key={trip.id}
          className={`trip-card ${editingId === trip.id ? "editing-card" : ""}`}
        >
          <div className="trip-card-top">
            <div>
              <p className="trip-kicker">Destination</p>
              <h3>{trip.destination}</h3>
            </div>

            <span className={statusClass(trip.status)}>{trip.status}</span>
          </div>

          <div className="trip-info-grid">
            <div className="info-box">
              <span>Date</span>
              <strong>{trip.travelDate ? trip.travelDate.split("T")[0] : "-"}</strong>
            </div>

            <div className="info-box">
              <span>Travelers</span>
              <strong>{trip.travelers}</strong>
            </div>

            <div className="info-box">
              <span>Budget</span>
              <strong>€ {Number(trip.budget).toFixed(2)}</strong>
            </div>
          </div>

          <div className="trip-notes">
            <span>Notes</span>
            <p>{trip.notes || "No notes added."}</p>
          </div>

          <div className="trip-actions">
            <button onClick={() => onEdit(trip)}>Edit</button>
            <button className="danger-btn" onClick={() => onDelete(trip.id)}>
              Delete
            </button>
          </div>
        </article>
      ))}
    </div>
  );
}