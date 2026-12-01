import { Outlet } from "react-router";
import Sidebar from "./Sidebar";

function Layout() {
  return (
    <div className="app-layout">
      <Sidebar />

      <main>
        <Outlet />
      </main>
    </div>
  );
}

export default Layout;