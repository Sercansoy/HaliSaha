import { useState, useEffect } from "react";
import { useLocation, useNavigate } from "react-router";
import "./App.css";
import PitchCard from "./PitchCard";

const API_URL = import.meta.env.VITE_API_URL;

const statusText = {
  Available: "Müsait",
  Booked: "Dolu",
  Past: "Geçmiş",
};
const reservationStatusText = {
  Pending: "Beklemede",
  Confirmed: "Onaylandı",
  Cancelled: "İptal edildi",
};

function formatDate(date) {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const day = String(date.getDate()).padStart(2, "0");

  return `${year}-${month}-${day}`;
}

function App() {
  const [facilities, setFacilities] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [selectedFacility, setSelectedFacility] = useState(null);
  const [selectedPitch, setSelectedPitch] = useState(null);
  const [availability, setAvailability] = useState(null);
  const [selectedDate, setSelectedDate] = useState(formatDate(new Date()));
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [token, setToken] = useState(() => localStorage.getItem("token"));
  const [loginError, setLoginError] = useState(null);
  const [reservationMessage, setReservationMessage] = useState(null);
  const [refreshKey, setRefreshKey] = useState(0);
  const [myReservations, setMyReservations] = useState(null);
  const [isRegister, setIsRegister] = useState(false);
  const [fullName, setFullName] = useState("");
  const [registerError, setRegisterError] = useState(null);
  const [passwordAgain, setPasswordAgain] = useState("");
  const page = useLocation().pathname;
  const navigate = useNavigate();

  function handleLogin() {
    fetch(`${API_URL}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ email, password }),
    })
      .then((res) => {
        if (!res.ok) {
          throw new Error("Email veya şifre hatalı");
        }
        return res.json();
      })
      .then((data) => {
        setToken(data.accessToken);
        localStorage.setItem("token", data.accessToken);
        setLoginError(null);
      })
      .catch((err) => {
        setLoginError(err.message);
      });
  }

  function handleRegister() {
    if (password !== passwordAgain) {
      setRegisterError("Şifreler aynı değil");
      return;
    }

    fetch(`${API_URL}/api/auth/register`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ fullName, email, password }),
    })
      .then(async (res) => {
        if (!res.ok) {
          const problem = await res.json();
          throw new Error(
            problem.detail ||
              "Bilgileri kontrol et, şifre en az 8 karakter olmalı",
          );
        }
        setIsRegister(false);
        handleLogin();
      })
      .catch((err) => {
        setRegisterError(err.message);
      });
  }

  function handleLogOut() {
    setToken(null);
    localStorage.removeItem("token");
    setMyReservations(null);
    setPassword("");
    navigate("/");
  }

  function handleReserve(slot) {
    fetch(`${API_URL}/api/reservations`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify({
        pitchId: selectedPitch.id,
        startTime: `${selectedDate}T${slot.startTime}`,
      }),
    })
      .then(async (res) => {
        if (res.status === 401) {
          handleLogOut();
          throw new Error("Oturumun süresi doldu, tekrar giriş yap");
        }
        if (res.status === 403) {
          throw new Error("Bu işlem için yetkin yok");
        }
        if (!res.ok) {
          const message = await res.text();
          throw new Error(message || "Rezervasyon oluşturulamadı");
        }
        return res.json();
      })
      .then(() => {
        setReservationMessage("Rezervasyon alındı.");
        setRefreshKey(refreshKey + 1);
      })
      .catch((err) => {
        setReservationMessage(err.message);
      });
  }

  function handleMyReservations() {
    fetch(`${API_URL}/api/reservations/my`, {
      method: "GET",
      headers: { Authorization: `Bearer ${token}` },
    })
      .then((res) => {
        if (res.status === 401) {
          handleLogOut();
          throw new Error("Oturum süresi doldu, tekrar giriş yap");
        }
        if (!res.ok) {
          throw new Error("Rezervasyonlar alınamadı");
        }
        return res.json();
      })
      .then((data) => {
        setMyReservations(data);
      })
      .catch((err) => {
        setReservationMessage(err.message);
      });
  }

  function handleCancel(id) {
    fetch(`${API_URL}/api/reservations/${id}/cancel`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify({}),
    })
      .then(async (res) => {
        if (res.status === 401) {
          handleLogOut();
          throw new Error("Oturum süresi doldu, tekrar giriş yap");
        }
        if (!res.ok) {
          const message = await res.text();
          throw new Error(message);
        }

        setReservationMessage("Rezervasyon iptal edildi.");
        handleMyReservations();
      })
      .catch((err) => {
        setReservationMessage(err.message);
      });
  }

  useEffect(() => {
    fetch(`${API_URL}/api/facilities`)
      .then((res) => {
        if (!res.ok) {
          throw new Error("Tesisler yüklenmedi");
        }
        return res.json();
      })
      .then((data) => setFacilities(data))
      .catch((err) => {
        setError(err.message);
      })
      .finally(() => {
        setLoading(false);
      });
  }, []);

  useEffect(() => {
    if (!selectedPitch) return;
    fetch(
      `${API_URL}/api/pitches/${selectedPitch.id}/availability?date=${selectedDate}`,
    )
      .then((res) => {
        if (!res.ok) {
          throw new Error("Saatler yüklenmedi");
        }
        return res.json();
      })
      .then((data) => {
        setAvailability(data);
      })
      .catch((err) => {
        setError(err.message);
      });
  }, [selectedPitch, selectedDate, refreshKey]);

  useEffect(() => {
    if (page === "/rezervasyonlarim" && token) {
      handleMyReservations();
    }
  }, [page, token]);

  if (loading) return <p>Yükleniyor...</p>;
  if (error) return <p>{error}</p>;

  const today = formatDate(new Date());

  const tomorrowDate = new Date();
  tomorrowDate.setDate(tomorrowDate.getDate() + 1);
  const tomorrow = formatDate(tomorrowDate);

  const dayAfterDate = new Date();
  dayAfterDate.setDate(dayAfterDate.getDate() + 2);
  const dayAfter = formatDate(dayAfterDate);

  const dates = [today, tomorrow, dayAfter];

  const dateLabels = ["Bugün", "Yarın", "Öbür gün"];

  return (
    <section id="center">
      <header className="header">
        <h1>HalıSaha</h1>

        {token ? (
          <div className="header-actions">
            <button type="button" onClick={() => navigate("/")}>
              Ana sayfa
            </button>
            <button
              type="button"
              onClick={() => {
                navigate("/rezervasyonlarim");
              }}
            >
              Rezervasyonlarım
            </button>
            <button type="button" onClick={handleLogOut}>
              Çıkış yap
            </button>
          </div>
        ) : (
          <div className="header-actions">
            <input
              type="email"
              placeholder="E-posta"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />
            <input
              type="password"
              placeholder="Şifre"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />
            <button type="button" onClick={handleLogin}>
              Giriş yap
            </button>

            <button
              type="button"
              onClick={() => {
                setIsRegister(true);
                setRegisterError(null);
              }}
            >
              Kayıt ol
            </button>
            {loginError && <p>{loginError}</p>}
          </div>
        )}
      </header>
      <main className="content">
        {reservationMessage && <p>{reservationMessage}</p>}
        {page === "/rezervasyonlarim" && myReservations && (
          <h2>Rezervasyonlarım</h2>
        )}
        {page === "/rezervasyonlarim" &&
          myReservations &&
          myReservations.map((r) => {
            const parts = r.startTime.split("T");
            const date = parts[0];
            const time = parts[1].slice(0, 5);

            const dateParts = date.split("-");
            const formattedDate = `${dateParts[2]}.${dateParts[1]}.${dateParts[0]}`;
            const isPast = new Date(r.startTime) < new Date();

            return (
              <div
                key={r.id}
                className={
                  r.status === "Cancelled" || isPast ? "card passive" : "card"
                }
              >
                <p className="slot-time">
                  {formattedDate} {time}
                </p>
                <p>{r.price ? `${r.price} TL` : "Fiyat yok"}</p>
                <p className="slot-status">{reservationStatusText[r.status]}</p>

                {r.status === "Pending" && !isPast && (
                  <button
                    type="button"
                    className="cancel-button"
                    onClick={() => handleCancel(r.id)}
                  >
                    İptal et
                  </button>
                )}
              </div>
            );
          })}

        {page === "/" && (
          <>
            <div>
              <h2>Tesisler</h2>
            </div>

            {facilities.map((x) => (
              <div
                key={x.id}
                className={
                  x.id === selectedFacility?.id
                    ? "card clickable selected"
                    : "card clickable"
                }
                onClick={() => {
                  setSelectedFacility(x);
                  setSelectedPitch(null);
                  setAvailability(null);
                }}
              >
                <p>
                  {x.name} - {x.district}
                </p>
              </div>
            ))}

            {selectedFacility &&
              selectedFacility.pitches.map((p) => (
                <PitchCard
                  key={p.id}
                  name={p.name}
                  isIndoor={p.isIndoor}
                  isSelected={p.id === selectedPitch?.id}
                  onClick={() => {
                    setSelectedPitch(p);
                  }}
                />
              ))}

            {selectedPitch &&
              dates.map((d, index) => (
                <button
                  key={d}
                  onClick={() => {
                    setSelectedDate(d);
                  }}
                  className={
                    d === selectedDate ? "date-button active" : "date-button"
                  }
                >
                  {dateLabels[index]}
                </button>
              ))}

            {availability && (
              <div className="slot-list">
                {availability.slots.map((s) => (
                  <div
                    key={s.startTime}
                    className={
                      s.status === "Available" ? "card" : "card passive"
                    }
                  >
                    <p className="slot-time"> {s.startTime.slice(0, 5)}</p>
                    <p> {s.price} TL</p>
                    <p className="slot-status"> {statusText[s.status]}</p>
                    {s.status === "Available" && (
                      <button
                        type="button"
                        className="reserve-button"
                        onClick={() => handleReserve(s)}
                      >
                        Rezerve et
                      </button>
                    )}
                  </div>
                ))}
              </div>
            )}
            {availability && availability.slots.length === 0 && (
              <p>Bu gün için müsait saat yok</p>
            )}
          </>
        )}
      </main>
      {isRegister && (
        <div className="overlay">
          <div className="modal">
            <h2>Kayıt ol</h2>

            <input
              type="text"
              placeholder="Ad Soyad"
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
            />
            <input
              type="email"
              placeholder="E-posta"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />
            <input
              type="password"
              placeholder="Şifre (en az 8 karakter)"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />
            <input
              type="password"
              placeholder="Şifre tekrar"
              value={passwordAgain}
              onChange={(e) => setPasswordAgain(e.target.value)}
            />
            {registerError && <p>{registerError}</p>}
            <button
              type="button"
              className="reserve-button"
              onClick={handleRegister}
            >
              Kayıt ol
            </button>
            <button type="button" onClick={() => setIsRegister(false)}>
              Kapat
            </button>
          </div>
        </div>
      )}
    </section>
  );
}

export default App;
