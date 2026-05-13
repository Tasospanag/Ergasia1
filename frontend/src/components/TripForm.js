export default function TripForm({
  form,
  errors,
  editing,
  onChange,
  onSubmit,
  onCancel
}) {
  return (
    <form className="trip-form" onSubmit={onSubmit}>
      <div className="form-group">
        <label>Destination</label>
        <input
          name="destination"
          value={form.destination}
          onChange={onChange}
          placeholder="e.g. Rome"
        />
        {errors.destination && <small>{errors.destination}</small>}
      </div>

      <div className="two-col-grid">
        <div className="form-group">
          <label>Travel date</label>
          <input
            type="date"
            name="travelDate"
            value={form.travelDate}
            onChange={onChange}
          />
          {errors.travelDate && <small>{errors.travelDate}</small>}
        </div>

        <div className="form-group">
          <label>Travelers</label>
          <input
            type="number"
            min="1"
            name="travelers"
            value={form.travelers}
            onChange={onChange}
          />
          {errors.travelers && <small>{errors.travelers}</small>}
        </div>
      </div>

      <div className="two-col-grid">
        <div className="form-group">
          <label>Budget (€)</label>
          <input
            type="number"
            min="0"
            step="0.01"
            name="budget"
            value={form.budget}
            onChange={onChange}
          />
          {errors.budget && <small>{errors.budget}</small>}
        </div>

        <div className="form-group">
          <label>Status</label>
          <select
            className="ui-input"
            name="status"
            value={form.status}
            onChange={onChange}
          >
            <option value="Planned">Planned</option>
            <option value="Booked">Booked</option>
            <option value="Completed">Completed</option>
          </select>
          {errors.status && <small>{errors.status}</small>}
        </div>
      </div>

      <div className="form-group">
        <label>Notes</label>
        <textarea
          name="notes"
          value={form.notes}
          onChange={onChange}
          placeholder="flight, hotel, activities, reminders..."
          rows="4"
        />
      </div>

      <div className="form-actions">
        <button type="submit">
          {editing ? "Update trip" : "Create trip"}
        </button>

        {editing && (
          <button type="button" className="secondary-btn" onClick={onCancel}>
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}