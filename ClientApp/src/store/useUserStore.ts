import { create } from "zustand";
import axios from "axios";

interface UserState {
    email: string | null;
    name: string | null;
    maxTokens: number;
    isLoading: boolean;
    setUser: (email: string, name: string) => Promise<void>;
}

export const useUserStore = create<UserState>((set) => ({
    email: null,
    name: null,
    maxTokens: 0,
    isLoading: false,

    setUser: async (email, name) => {
        set({ isLoading: true });

        try {
            const res = await axios.post("https://localhost:7010/api/UserLogin", {
                email,
                name,
            });

            set({
                email,
                name,
                maxTokens: res.data.maxTokens,
                isLoading: false,
            });
        } catch (err) {
            console.error("Error fetching user tokens:", err);
            set({ isLoading: false });
        }
    },
}));
