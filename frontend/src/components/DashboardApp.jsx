import { Routes, Route } from 'react-router-dom';
import AppNavbar from './Navbar';
import Home from '../pages/Home';
import AnalisisUploader from "../pages/AnalisisUploader"; // 🔹 Importar el componente (te faltaba esta línea)


function DashboardApp() {
  return (
    <>
      <AppNavbar /> {/* Navbar solo dentro del dashboard */}
      <div className="container mt-4">
        <Routes>
<Route index element={<Home />} />  {/* Ruta principal del dashboard */}
<Route path="analisis_lexico" element={<AnalisisUploader />} /> {/* Ruta interna */}

        </Routes>
      </div>
    </>
  );
}

export default DashboardApp;
