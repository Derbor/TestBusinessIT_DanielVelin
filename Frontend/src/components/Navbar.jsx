export default function Navbar({ setActiveTab }) {
  return (
    <nav>
      <button onClick={() => setActiveTab("clients")}>Clientes</button>
      <button onClick={() => setActiveTab("services")}>Servicios</button>
    </nav>
  );
}
