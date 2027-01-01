export default function RegisterModal({
  fullName,
  email,
  password,
  passwordAgain,
  error,
  onFullNameChange,
  onEmailChange,
  onPasswordChange,
  onPasswordAgainChange,
  onRegister,
  onClose,
}) {
  return (
    <div className="overlay">
      <div className="modal">
        <h2>Kayıt ol</h2>

        <input
          type="text"
          placeholder="Ad Soyad"
          value={fullName}
          onChange={(e) => onFullNameChange(e.target.value)}
        />
        <input
          type="email"
          placeholder="E-posta"
          value={email}
          onChange={(e) => onEmailChange(e.target.value)}
        />
        <input
          type="password"
          placeholder="Şifre (en az 8 karakter)"
          value={password}
          onChange={(e) => onPasswordChange(e.target.value)}
        />
        <input
          type="password"
          placeholder="Şifre tekrar"
          value={passwordAgain}
          onChange={(e) => onPasswordAgainChange(e.target.value)}
        />
        {error && <p>{error}</p>}
        <button
          type="button"
          className="reserve-button"
          onClick={onRegister}
        >
          Kayıt ol
        </button>
        <button type="button" onClick={onClose}>
          Kapat
        </button>
      </div>
    </div>
  );
}
