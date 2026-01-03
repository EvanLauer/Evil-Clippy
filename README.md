# 📎 Evil Clippy

> **"It looks like you're trying to use a computer. Would you like me to make that difficult?"**

**Evil Clippy** is a desktop annoyance application designed for Windows. It resurrects the classic Microsoft Office Assistant but strips away the helpfulness, replacing it with pure sarcasm, distractions, and a bad attitude.

Designed as "psychological warfare" malware for Red Team/Blue Team scenarios (CCDC/CPTC), Evil Clippy persists on the desktop to distract defenders, lower morale, and interrupt workflows with "helpful" observations about their failing security posture.

## 🧐 What Does It Do?

He doesn't steal passwords. He doesn't encrypt files. He just **won't go away**.

* **The Classic Look:** A faithful recreation of the original Clippy character using standard desktop windowing.
* **The Animations:** He idles, he writes, he looks around suspiciously, and he knocks on your screen.
* **Persistent & Annoying:** He floats on top of other windows, ensuring he is always part of the conversation.

### 🧠 The Smartass AI (Context Awareness)
Clippy monitors your active window titles to deliver specific, targeted insults based on what you are trying to accomplish:

* **If you open a Terminal / CMD:**
    * *"Oh, is that a terminal? You must feel like a real hacker."*
* **If you open PowerShell:**
    * *"I see you're using PowerShell. Are you going to Copy-Paste that from StackOverflow?"*
* **If you open Server Manager:**
    * *"Checking Server Manager again? Hoping the red lights turned green by themselves?"*
* **If you open Chrome/Edge:**
    * *"Googling 'how to secure windows'? Good luck with that."*

*(If you aren't doing anything interesting, he defaults to randomized insults every 2-3 minutes just to remind you he is there.)*

## 🎯 Target Environment

* **OS:** Compatible with most modern Windows installations (Windows 10, 11, Server 2016/2019/2022, etc.).
* **Role:** Pre-installed "Malware" / Adware.
* **Process Name:** `SystemColorMgr.exe` (Stealth).
* **Impact:** Low technical impact, High psychological impact (Annoyance).

## 📥 Installation / Deployment

*(Since this is often pre-installed for competitions)*

1.  **Stealth Naming:** The executable is compiled/renamed as **`SystemColorMgr.exe`**. This allows it to blend in with legitimate Windows system processes in Task Manager.
2.  **Placement:** Drop the executable in a semi-hidden system directory (e.g., `C:\Windows\System32\` or `C:\ProgramData\Microsoft\`).
3.  **Persistence:** Add a registry Run Key or a Scheduled Task pointing to `SystemColorMgr.exe`.
4.  **Run it:** Watch the RDP session for signs of user frustration.

## ⚙️ Configuration

Clippy runs on a randomized timer loop (default: ~2-3 minutes) for idle remarks, but triggers immediately on specific window detection events.

*To modify his triggers or add meaner insults, edit the `remarks.txt` or source code strings before compiling.*

---

## ⚠️ Disclaimer

**For Educational and Training Purposes Only.**

Evil Clippy is designed for authorized cybersecurity competitions to simulate "Grayware" or "Adware" distractions. Do not deploy this on production systems unless you want your sysadmins to throw their monitors out the window.

---

> *"I see you're reading the README. You must be desperate."*
> — **Evil Clippy**
