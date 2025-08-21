import { useEffect, useState } from "react";
import { API_BASE_URL } from "../constants/api";
import Swal from 'sweetalert2';
import axios from "axios";

export default function Services() {
  const [services, setServices] = useState([]);
  const [form, setForm] = useState({ id: null, name: "", description: "" });

  useEffect(() => {
    fetchServices();
  }, []);

  const fetchServices = async () => {
    try {
      const res = await axios.get(`${API_BASE_URL}/service/list`);
      setServices(res.data);
    } catch (err) {
      console.error(err);
    }
  };

  const addService = async () => {
    if (!form.name || !form.description) return alert("Complete all the fields");
    try {
      await axios.post(`${API_BASE_URL}/service/create`, {
        name: form.name,
        description: form.description,
      });
      setForm({ id: null, name: "", description: "" });
      fetchServices();
    } catch (err) {
      Swal.fire({
        icon: 'error',
        title: 'Oops...',
        text: err.response?.data || "ERROR CREATING A SERVICE",
      });
    }
  };

  const updateService = async () => {
    if (!form.id || !form.name || !form.description) return alert("Complete all the fields");
    try {
      await axios.put(`${API_BASE_URL}/service/update?id=${form.id}`, {
        name: form.name,
        description: form.description,
      });
      setForm({ id: null, name: "", description: "" });
      fetchServices();
    } catch (err) {
      Swal.fire({
        icon: 'error',
        title: 'Oops...',
        text: err.response?.data || "ERROR UPDATING THE SERVICE",
      });
    }
  };

  const deleteService = async (id) => {
    try {
      await axios.delete(`${API_BASE_URL}/service/delete?id=${id}`);
      fetchServices();
    } catch (err) {
      Swal.fire({
        icon: 'error',
        title: 'Oops...',
        text: err.response?.data || "ERROR DELETING THE SERVICE",
      });
    }
  };

  const editService = (service) => {
    setForm({ id: service.id, name: service.name, description: service.description });
  };

  return (
    <div className="section">
      <h2>Admin Services</h2>

      <div style={{ display: "flex", gap: "5px", marginBottom: "10px" }}>
        <input
          type="text"
          placeholder="Name"
          value={form.name}
          onChange={(e) => setForm({ ...form, name: e.target.value })}
        />
        <input
          type="text"
          placeholder="Description"
          value={form.description}
          onChange={(e) => setForm({ ...form, description: e.target.value })}
        />
        {form.id ? (
          <button className="action-btn" onClick={updateService}>
            Update
          </button>
        ) : (
          <button className="action-btn" onClick={addService}>
            Add
          </button>
        )}
      </div>

      <table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Name</th>
            <th>Description</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {services.map((s) => (
            <tr key={s.id}>
              <td>{s.id}</td>
              <td>{s.name}</td>
              <td>{s.description}</td>
              <td>
                <button
                  className="action-btn"
                  onClick={() => deleteService(s.id)}
                  style={{ backgroundColor: "#dc2626", marginLeft: "5px" }}
                >
                  Delete
                </button>
                <button
                  className="action-btn"
                  onClick={() => editService(s)}
                  style={{ backgroundColor: "#f59e0b", marginLeft: "5px" }}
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
