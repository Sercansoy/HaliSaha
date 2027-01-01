import { useNavigate } from "react-router";

export default function Header({
  token,
  email,
  password,
  loginError,
  onEmailChange,
  onPasswordChange,
  onLogin,
  onLogOut,
  onRegisterClick,
}) {
  const navigate = useNavigate();

  return (
    <header className="header">
      <h1>
        Halı<span>Saha</span>
      </h1>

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
          <button type="button" onClick={onLogOut}>
            Çıkış yap
          </button>
        </div>
      ) : (
        <div className="header-actions">
          <input
            type="email"
            placeholder="E-posta"
            value={email}
            onChange={(e) => onEmailChange(e.target.value)}
          />
          <input
            type="password"
            placeholder="Şifre"
            value={password}
            onChange={(e) => onPasswordChange(e.target.value)}
          />
          <button type="button" onClick={onLogin}>
            Giriş yap
          </button>

          <button type="button" onClick={onRegisterClick}>
            Kayıt ol
          </button>
          {loginError && <p>{loginError}</p>}
        </div>
      )}
    </header>
  );
}
