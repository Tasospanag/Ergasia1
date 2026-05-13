import { useEffect, useMemo, useState } from "react";
import TripForm from "./components/TripForm";
import TripsBoard from "./components/TripsBoard";
import "./App.css";

const API = "http://localhost:5049/api/TripPlans";

export default function App() {
  const [trips, setTrips] = useState([]);
  const [page, setPage] = useState(1);
  const [pageSize] = useState(6);
  const [total, setTotal] = useState(0);

  const [sortBy, setSortBy] = useState("travelDate");
  const [sortDirection, setSortDirection] = useState("asc");

  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("All");

  const [editingId, setEditingId] = useState(null);

  const [form, setForm] = useState({
    destination: "",
    travelDate: "",
    travelers: 1,
    budget: 0,
    status: "Planned",
    notes: ""
  });

  const [errors, setErrors] = useState({});

  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  const loadTrips = () => {
    const params = new URLSearchParams({
      page,
      pageSize,
      sortBy,
      sortDirection
    });

    if (search) params.append("search", search);
    if (statusFilter && statusFilter !== "All") params.append("status", statusFilter);

    fetch(`${API}?${params}`)
      .then(res => res.json())
      .then(data => {
        setTrips(data.items || []);
        setTotal(data.totalItems || 0);
      })
      .catch(err => console.error("Load trips error:", err));
  };

  useEffect(() => {
    loadTrips();
  }, [page, sortBy, sortDirection, search, statusFilter]);

  const stats = useMemo(() => {
    const planned = trips.filter(t => t.status === "Planned").length;
    const booked = trips.filter(t => t.status === "Booked").length;
    const completed = trips.filter(t => t.status === "Completed").length;

    return {
      total,
      planned,
      booked,
      completed
    };
  }, [trips, total]);

  const validate = () => {
    const e = {};

    if (!form.destination.trim()) {
      e.destination = "Destination is required";
    }

    if (!form.travelDate) {
      e.travelDate = "Travel date is required";
    }

    if (Number(form.travelers) < 1) {
      e.travelers = "Travelers must be at least 1";
    }

    if (Number(form.budget) < 0) {
      e.budget = "Budget cannot be negative";
    }

    if (!form.status) {
      e.status = "Status is required";
    }

    setErrors(e);
    return Object.keys(e).length === 0;
  };

  const reset = () => {
    setEditingId(null);
    setForm({
      destination: "",
      travelDate: "",
      travelers: 1,
      budget: 0,
      status: "Planned",
      notes: ""
    });
    setErrors({});
  };

  const submit = e => {
    e.preventDefault();

    if (!validate()) return;

    fetch(editingId ? `${API}/${editingId}` : API, {
      method: editingId ? "PUT" : "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        ...form,
        travelers: Number(form.travelers),
        budget: Number(form.budget)
      })
    })
      .then(async res => {
        if (!res.ok) {
          const txt = await res.text();
          throw new Error(txt);
        }

        reset();
        loadTrips();
      })
      .catch(err => {
        console.error("Submit trip error:", err);
        alert("Δεν αποθηκεύτηκε το trip.");
      });
  };

  const editTrip = trip => {
    setEditingId(trip.id);

    setForm({
      destination: trip.destination,
      travelDate: trip.travelDate ? trip.travelDate.split("T")[0] : "",
      travelers: trip.travelers,
      budget: trip.budget,
      status: trip.status,
      notes: trip.notes || ""
    });
  };

  const deleteTrip = id => {
    fetch(`${API}/${id}`, {
      method: "DELETE"
    })
      .then(res => {
        if (!res.ok && res.status !== 204) {
          throw new Error("Delete failed");
        }

        loadTrips();
      })
      .catch(err => console.error("Delete trip error:", err));
  };

  const handleChange = e => {
    const { name, value } = e.target;

    setForm({
      ...form,
      [name]: value
    });
  };

  return (
    <div className="app-shell">
      <nav className="topbar">
        <div className="brand">
          <span className="brand-badge">✈</span>
          <div>
            <strong>VoyageBoard</strong>
            <small>travel planner workspace</small>
          </div>
        </div>

        <div className="topbar-right">
          <span className="mini-pill">Planner</span>
          <span className="mini-pill">Dashboard</span>
        </div>
      </nav>

      <header className="hero-panel">
        <div className="hero-copy">
          <p className="eyebrow">SMART ITINERARY MANAGEMENT</p>
          <h1>Plan destinations, budgets and travel stages in one place</h1>
          <p>
            A polished dashboard for organizing upcoming trips, filtering by status,
            and keeping planning details visible in a cleaner, more premium layout.
          </p>
        </div>

        <div className="hero-stats">
          <div className="hero-stat-box">
            <span>Total trips</span>
            <strong>{stats.total}</strong>
          </div>
          <div className="hero-stat-box">
            <span>Planned</span>
            <strong>{stats.planned}</strong>
          </div>
          <div className="hero-stat-box">
            <span>Booked</span>
            <strong>{stats.booked}</strong>
          </div>
          <div className="hero-stat-box">
            <span>Completed</span>
            <strong>{stats.completed}</strong>
          </div>
        </div>
      </header>

      <main className="workspace-grid">
        <section className="feed-section">
          <div className="section-toolbar">
            <div>
              <h2>Trip feed</h2>
              <p>Browse all planned journeys in a card-based travel feed.</p>
            </div>
          </div>

          <TripsBoard
            trips={trips}
            editingId={editingId}
            onEdit={editTrip}
            onDelete={deleteTrip}
          />

          <div className="pagination-panel">
            <button disabled={page === 1} onClick={() => setPage(p => p - 1)}>
              Previous
            </button>

            <span>
              Page {page} / {totalPages}
            </span>

            <button disabled={page >= totalPages} onClick={() => setPage(p => p + 1)}>
              Next
            </button>
          </div>
        </section>

        <aside className="side-panel">
          <div className="panel-box">
            <h3>Search & Filters</h3>

            <div className="form-group">
              <label>Search</label>
              <input
                className="ui-input"
                placeholder="Destination or notes..."
                value={search}
                onChange={e => {
                  setSearch(e.target.value);
                  setPage(1);
                }}
              />
            </div>

            <div className="form-group">
              <label>Status filter</label>
              <select
                className="ui-input"
                value={statusFilter}
                onChange={e => {
                  setStatusFilter(e.target.value);
                  setPage(1);
                }}
              >
                <option value="All">All</option>
                <option value="Planned">Planned</option>
                <option value="Booked">Booked</option>
                <option value="Completed">Completed</option>
              </select>
            </div>

            <div className="form-group">
              <label>Sort trips</label>
              <select
                className="ui-input"
                value={`${sortBy}-${sortDirection}`}
                onChange={e => {
                  const [field, direction] = e.target.value.split("-");
                  setSortBy(field);
                  setSortDirection(direction);
                  setPage(1);
                }}
              >
                <option value="travelDate-asc">Date ↑</option>
                <option value="travelDate-desc">Date ↓</option>
                <option value="destination-asc">Destination A-Z</option>
                <option value="budget-desc">Budget ↓</option>
                <option value="budget-asc">Budget ↑</option>
                <option value="status-asc">Status A-Z</option>
              </select>
            </div>
          </div>

          <div className="panel-box">
            <h3>{editingId ? "Edit trip" : "Create trip"}</h3>
            <p className="side-subtitle">
              Add a travel plan with budget, people count and trip stage.
            </p>

            <TripForm
              form={form}
              errors={errors}
              editing={!!editingId}
              onChange={handleChange}
              onSubmit={submit}
              onCancel={reset}
            />
          </div>
        </aside>
      </main>
    </div>
  );
}