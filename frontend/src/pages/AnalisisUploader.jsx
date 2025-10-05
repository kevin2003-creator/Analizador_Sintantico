import { useState } from "react";
import axios from "axios";

function AnalisisUploader() {
  const [file, setFile] = useState(null);
  const [idioma, setIdioma] = useState("es");
  const [resultado, setResultado] = useState(null);

  const handleFileChange = (e) => {
    setFile(e.target.files[0]);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!file) {
      alert("Debes seleccionar un archivo .txt");
      return;
    }

    const formData = new FormData();
    formData.append("archivo", file);

    try {
      const res = await axios.post(
        `http://localhost:5248/api/analisis/procesar?idioma=${idioma}`,
        formData,
        { headers: { "Content-Type": "multipart/form-data" } }
      );
      setResultado(res.data);
    } catch (error) {
      console.error(error);
      alert("Error al procesar el archivo");
    }
  };

  return (
    <div className="container-fluid vh-100 d-flex align-items-center justify-content-center bg-light">
      <div className="row w-100">
        
        {/* Columna izquierda: Formulario */}
        <div className="col-md-4 d-flex align-items-center justify-content-center">
          <div className="card shadow p-4 w-100" style={{ maxWidth: "400px" }}>
            <h2 className="text-center mb-4">🔎 Análisis Léxico</h2>
            <form onSubmit={handleSubmit}>
              <div className="mb-3">
                <label className="form-label">Archivo TXT</label>
                <input
                  type="file"
                  accept=".txt"
                  className="form-control"
                  onChange={handleFileChange}
                />
              </div>

              <div className="mb-3">
                <label className="form-label">Idioma</label>
                <select
                  className="form-select"
                  value={idioma}
                  onChange={(e) => setIdioma(e.target.value)}
                >
                  <option value="es">Español</option>
                  <option value="en">Inglés</option>
                  <option value="zh">Chino</option>
                </select>
              </div>

              <button type="submit" className="btn btn-primary w-100">
                Procesar
              </button>
            </form>
          </div>
        </div>

        {/* Columna derecha: Resultado */}
        <div className="col-md-8 d-flex align-items-center">
          {resultado && (
            <div className="card shadow p-4 w-100" style={{ maxHeight: "80vh", overflowY: "auto" }}>
              <h4>📊 Resultado</h4>
              <p>
                <strong>Total palabras:</strong> {resultado.totalPalabras}
              </p>

              <h5>Top Frecuentes</h5>
              <ul className="list-group mb-3">
                {resultado.topFrecuentes?.map((item, idx) => (
                  <li
                    key={idx}
                    className="list-group-item d-flex justify-content-between"
                  >
                    {item.palabra}{" "}
                    <span className="badge bg-success">{item.conteo}</span>
                  </li>
                ))}
              </ul>

              <h5>Menos Frecuentes</h5>
              <ul className="list-group mb-3">
                {resultado.menosFrecuentes?.map((item, idx) => (
                  <li
                    key={idx}
                    className="list-group-item d-flex justify-content-between"
                  >
                    {item.palabra}{" "}
                    <span className="badge bg-danger">{item.conteo}</span>
                  </li>
                ))}
              </ul>

              <h5>Pronombres</h5>
              <ul className="list-group mb-3">
                {resultado.pronombres?.map((p, idx) => (
                  <li key={idx} className="list-group-item">{p}</li>
                ))}
              </ul>

              <h5>Nombres</h5>
              <ul className="list-group mb-3">
                {resultado.nombres?.map((n, idx) => (
                  <li key={idx} className="list-group-item">{n}</li>
                ))}
              </ul>

              <h5>Sustantivos</h5>
              <ul className="list-group mb-3">
                {resultado.sustantivos?.map((s, idx) => (
                  <li key={idx} className="list-group-item">{s}</li>
                ))}
              </ul>

              <h5>Verbos</h5>
              <ul className="list-group mb-3">
                {resultado.verbos?.map((v, idx) => (
                  <li key={idx} className="list-group-item">{v}</li>
                ))}
              </ul>

              <h5>Otros</h5>
              <ul className="list-group mb-3">
                {resultado.otros?.map((o, idx) => (
                  <li key={idx} className="list-group-item">{o}</li>
                ))}
              </ul>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

export default AnalisisUploader;