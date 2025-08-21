import { useEffect, useState } from "react";
import { API_BASE_URL } from "../constants/api";
import Swal from 'sweetalert2';
import axios from "axios";

export default function Clients() {
  const [clients, setClients] = useState([]);
  const [form, setForm] = useState({ email: "", name: "" });
  const [isEditing, setIsEditing] = useState(false);

  useEffect(() => {
    fetchClients();
  }, []);

  const fetchClients = async () => {
    try {
      const res = await axios.get(`${API_BASE_URL}/client/list`);
      setClients(res.data);
    } catch (err) {
      console.error(err);
    }
  };

  const addClient = async () => {
    if (!form.email || !form.name) return alert("Complete all the fields");
    try {
      await axios.post(`${API_BASE_URL}/client/register`, form);
      setForm({ email: "", name: "" });
      fetchClients();
    } catch (err) {
      Swal.fire({
        icon: 'error',
        title: 'Oops...',
        text: err.response?.data || 'ERROR CREATING CLIENT',
      });
    }
  };

  const updateClient = async () => {
    if (!form.email || !form.name) return alert("Complete all the fields");
    try {
      await axios.put(`${API_BASE_URL}/client/update`, form);
      setForm({ email: "", name: "" });
      setIsEditing(false);
      fetchClients();
    } catch (err) {
      Swal.fire({
        icon: 'error',
        title: 'Oops...',
        text: err.response?.data || 'ERROR UPDATING THE CLIENT',
      });
    }
  };

  const deleteClient = async (email) => {
    try {
      await axios.delete(`${API_BASE_URL}/client/delete?email=${email}`);
      fetchClients();
    } catch (err) {
      Swal.fire({
        icon: 'error',
        title: 'Oops...',
        text: err.response?.data || 'ERROR DELETING THE CLIENT',
      });
    }
  };

  const editClient = (client) => {
    setForm({ email: client.email, name: client.name });
    setIsEditing(true);
  };

  return (
    <div className="section">
      <h2>Admin Clients</h2>

      <div style={{ display: "flex", gap: "5px", marginBottom: "10px", flexWrap: "wrap" }}>
        <input
          type="email"
          placeholder="Email"
          value={form.email}
          disabled={isEditing}
          onChange={(e) => setForm({ ...form, email: e.target.value })}
        />
        <input
          type="text"
          placeholder="Name"
          value={form.name}
          onChange={(e) => setForm({ ...form, name: e.target.value })}
        />
        {isEditing ? (
          <button className="action-btn" onClick={updateClient}>
            Update
          </button>
        ) : (
          <button className="action-btn" onClick={addClient}>
            Add
          </button>
        )}
      </div>
      <table>
        <thead>
          <tr>
            <th>Email</th>
            <th>Name</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {clients.map((c) => (
            <tr key={c.email}>
              <td>{c.email}</td>
              <td>{c.name}</td>
              <td style={{ display: "flex", gap: "5px" }}>
                <button
                  className="action-btn"
                  onClick={() => deleteClient(c.email)}
                  style={{ backgroundColor: "#dc2626" }}
                >
                  Delete
                </button>
                <button
                  className="action-btn"
                  onClick={() => editClient(c)}
                  style={{ backgroundColor: "#f59e0b" }}
                >
                  Edit
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
