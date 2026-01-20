import { Link } from "react-router-dom";

export default function Login() {
  return (
    <div className="min-h-screen flex flex-col items-center justify-center gap-4 bg-gray-100">
      <h1 className="text-3xl font-bold text-blue-600">Login</h1>

      <div className="flex gap-4 text-sm">
        <Link className="text-blue-600 underline" to="/register">
          Go to Register
        </Link>
        <Link className="text-blue-600 underline" to="/dashboard">
          Go to Dashboard
        </Link>
      </div>
    </div>
  );
}
