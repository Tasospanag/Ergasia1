export default function RecordForm({ form, errors, editing, onChange, onSubmit, onCancel }) {
  return (
    <form onSubmit={onSubmit}>
      <div>
        <label>Name:</label>
        <input name="name" value={form.name} onChange={onChange} />
        {errors.name && <div style={{ color: "red" }}>{errors.name}</div>}
      </div>

      <div>
        <label>Date:</label>
        <input type="date" name="date" value={form.date} onChange={onChange} />
        {errors.date && <div style={{ color: "red" }}>{errors.date}</div>}
      </div>

      <label>
        <input type="checkbox" name="activation"
               checked={form.activation} onChange={onChange} />
        Active
      </label>

      <br />

      <button type="submit">{editing ? "Update" : "Add"}</button>
      {editing && <button type="button" onClick={onCancel}>Cancel</button>}
    </form>
  );
}