import Clients from "./components/Clients";
import Services from "./components/Services";
import "./App.css";

export default function App() {
  return (
    <div className="app-container">
      <div className="section-wrapper">
        <Clients />
      </div>
      <div className="section-wrapper">
        <Services />
      </div>
    </div>
  );
}
