/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./DepEdLLC/Components/**/*.{razor,html,cshtml}",
    "./DepEdLLC/Pages/**/*.{razor,html,cshtml}",
    "./DepEdLLC/**/*.razor"
  ],
  theme: {
    extend: {
      colors: {
        primary: '#1b6ec2',
        secondary: '#006bb7',
      }
    },
  },
  plugins: [
    require('tailwind-scrollbar')({ nocompatible: true }),
  ],
}
