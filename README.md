# TrafficLight & Pool Club Controls

A C# Windows Forms solution implementing robust **Custom User Controls**. This project consolidates a billiard management system and a traffic signal simulator into a single, modular namespace.

## 📦 Components

### 1. Pool Club Control (`uclPoolClub`)
A management interface for billiard tables that handles time tracking and automated billing.

**Features:**
- **Session Management:** Start/Stop/End game workflow.
- **Automated Billing:** Calculates total fees based on a configurable hourly rate upon game completion.
- **Custom Event Handling:** Triggers `GameEnded` event, passing encapsulated data (Time, Duration, Total Fee) to the parent form.

**Configuration:**
| Property | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `PlayerName` | `string` | "Player 1" | Displays the current player's name. |
| `TableName` | `string` | "Table1" | Title of the control group. |
| `HourlyRate` | `float` | `10` | The cost per hour used for final fee calculation. |

---

### 2. Traffic Light Control (`urlTrafficLight`)
A fully configurable traffic signal simulator with visual state management.

**Features:**
- **State Machine:** Cyclical logic handling (Red ➔ Orange ➔ Green).
- **Visual Feedback:** Synchronized updates between the signal image and the countdown timer.
- **Dynamic Timing:** Individual duration settings for each light color.

**Configuration:**
| Property | Default (sec) | Description |
| :--- | :--- | :--- |
| `RedTime` | 9 | Duration for the Red signal. |
| `OrangeTime` | 6 | Duration for the Orange signal. |
| `GreenTime` | 3 | Duration for the Green signal. |

---

## 💻 Usage Example

### Handling the Pool Game Event
```csharp
private void uclPoolClub1_GameEnded(object sender, uclPoolClub.EventArgsEndGame e)
{
    // Access calculation results from the custom event arguments
    MessageBox.Show($"Total Fee: {e.totalFess:C}");
}