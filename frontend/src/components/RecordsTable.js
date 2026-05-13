export default function RecordsTable({
  records, editingId, onEdit, onDelete, onSort, sortBy, sortDirection
}) {
  const arrow = col =>
    sortBy === col ? (sortDirection === "asc" ? " ▲" : " ▼") : "";

  return (
    <table border="1" cellPadding="8">
      <thead>
        <tr>
          <th onClick={() => onSort("id")}>ID{arrow("id")}</th>
          <th onClick={() => onSort("name")}>Name{arrow("name")}</th>
          <th onClick={() => onSort("date")}>Date{arrow("date")}</th>
          <th onClick={() => onSort("activation")}>Active{arrow("activation")}</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        {records.map(r => (
          <tr key={r.id} className={editingId === r.id ? "editing-row" : ""}>
            <td>{r.id}</td>
            <td>{r.name}</td>
            <td>{new Date(r.date).toLocaleDateString()}</td>
            <td>{r.activation ? "Yes" : "No"}</td>
            <td>
              <button onClick={() => onEdit(r)}>Edit</button>{" "}
              <button onClick={() => onDelete(r.id)}>Delete</button>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}