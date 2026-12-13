import defaultTheme from 'tailwindcss/defaultTheme';
import forms from '@tailwindcss/forms';

/** @type {import('tailwindcss').Config} */
export default {
    content: [
        './vendor/laravel/framework/src/Illuminate/Pagination/resources/views/*.blade.php',
        './storage/framework/views/*.php',
        './resources/views/**/*.blade.php',
    ],

    theme: {
        extend: {
            fontFamily: {
                sans: ['Figtree', ...defaultTheme.fontFamily.sans],
            },
            colors: {
                primary: {
                    50: '#e8f0f5',
                    100: '#d4e4ec',
                    200: '#a8c9d9',
                    300: '#8ba9ba',
                    400: '#7a9aae',
                    500: '#3d5a6c',
                    600: '#2c4557',
                    700: '#243a48',
                    800: '#1d2e3a',
                    900: '#16232c',
                },
                accent: {
                    50: '#faf8f4',
                    100: '#f5f1ea',
                    200: '#ebe4d5',
                    300: '#e8dcc8',
                    400: '#d4c4a8',
                    500: '#c9b899',
                    600: '#b5a384',
                    700: '#998768',
                    800: '#6d5f49',
                    900: '#1a1614',
                },
            },
        },
    },

    plugins: [forms],
};
