import { Routes, Route, Navigate } from "react-router-dom";
import { AuthProvider, useAuth } from "./context/AuthContext.jsx";
import Navbar from "./components/Navbar.jsx";
import ProtectedRoute from "./components/ProtectedRoute.jsx";
import EquipmentList from "./pages/EquipmentList.jsx";
import EquipmentDetails from "./pages/EquipmentDetails.jsx";
import AddEquipment from "./pages/AddEquipment.jsx";
import EditEquipment from "./pages/EditEquipment.jsx";
import MyListings from "./pages/MyListings.jsx";
import MyBookings from "./pages/MyBookings.jsx";
import ReceivedRequests from "./pages/ReceivedRequests.jsx";
import Login from "./pages/Login.jsx";
import Register from "./pages/Register.jsx";

function AppRoutes() {
  const { loading } = useAuth();

  if (loading) {
    return <p className="container">Loading...</p>;
  }

  return (
    <>
      <Navbar />

      <main className="container">
        <Routes>
          {/* Public routes */}
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />

          {/* Login required */}
          <Route
            path="/"
            element={
              <ProtectedRoute>
                <EquipmentList />
              </ProtectedRoute>
            }
          />

          <Route
            path="/equipment/:id"
            element={
              <ProtectedRoute>
                <EquipmentDetails />
              </ProtectedRoute>
            }
          />

          {/* Owner-only routes */}
          <Route
            path="/equipment/new"
            element={
              <ProtectedRoute roles={["Owner"]}>
                <AddEquipment />
              </ProtectedRoute>
            }
          />

          <Route
            path="/equipment/:id/edit"
            element={
              <ProtectedRoute roles={["Owner"]}>
                <EditEquipment />
              </ProtectedRoute>
            }
          />

          <Route
            path="/my-listings"
            element={
              <ProtectedRoute roles={["Owner"]}>
                <MyListings />
              </ProtectedRoute>
            }
          />

          <Route
            path="/requests"
            element={
              <ProtectedRoute roles={["Owner"]}>
                <ReceivedRequests />
              </ProtectedRoute>
            }
          />

          {/* Farmer-only routes */}
          <Route
            path="/my-bookings"
            element={
              <ProtectedRoute roles={["Farmer"]}>
                <MyBookings />
              </ProtectedRoute>
            }
          />

          {/* Unknown routes */}
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
    </>
  );
}

function App() {
  return (
    <AuthProvider>
      <AppRoutes />
    </AuthProvider>
  );
}

export default App;
