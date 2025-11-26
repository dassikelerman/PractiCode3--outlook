import React, { useState } from "react";
import "./App.css";

function App() {
  const [subject, setSubject] = useState("");
  const [recipients, setRecipients] = useState("");
  const [body, setBody] = useState("");
  const [file, setFile] = useState(null);
  const [status, setStatus] = useState("");

  const handleSubmit = async (e) => {
    e.preventDefault();
    setStatus("שולח...");
    const formData = new FormData();
    formData.append("subject", subject);
    formData.append("recipients", recipients);
    formData.append("body", body);
    if (file) formData.append("attachment", file);

    try {
      const response = await fetch("http://localhost:5000/api/mail/send", {
        method: "POST",
        body: formData,
      });
      const result = await response.json();
      setStatus(result.message);
    } catch (err) {
      setStatus("שגיאה בשליחת המייל: " + err);
    }
  };

  return (
    <div className="container">
      <h1>שליחת קורות חיים</h1>
      <p className="intro">
        הזינו את פרטי המועמד וקובץ קורות החיים. לאחר לחיצה על "שליחה", 
        ייפתחו טיוטות מייל ב-Outlook לכל אחד מהנמענים.
      </p>
      <form className="form" onSubmit={handleSubmit}>
        <label>נושא המייל:</label>
        <input
          type="text"
          value={subject}
          onChange={(e) => setSubject(e.target.value)}
          placeholder="לדוגמה: מועמד למשרת מנהל פרויקטים"
          required
        />

        <label>כתובות נמענים (מופרדות בפסיק):</label>
        <input
          type="text"
          value={recipients}
          onChange={(e) => setRecipients(e.target.value)}
          placeholder="example1@company.com, example2@company.com"
          required
        />

        <label>גוף ההודעה:</label>
        <textarea
          value={body}
          onChange={(e) => setBody(e.target.value)}
          placeholder="לדוגמה: שלום, מצורף קורות החיים של המועמד..."
          required
        />

        <label>קובץ מצורף:</label>
        <input
          type="file"
          id="fileInput"
          onChange={(e) => setFile(e.target.files ? e.target.files[0] : null)}
        />
        <label htmlFor="fileInput" className="custom-file-btn">
          בחר קובץ
        </label>
        {file && <span className="file-name">{file.name}</span>}

        <button type="submit">שליחה</button>
      </form>
      {status && <p className="status">{status}</p>}
    </div>
  );
}

export default App;
